using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;

public class ProjectileControl : NetworkBehaviour
{
    [Header("Singleplayer pool")]
    [SerializeField] private GameObject[] projectiles;

    [SerializeField] private GameObject basicProjectileHolder;

    [Header("Animation")]
    [SerializeField] private Animator anim;
    
    public static Vector3 target;
    
    [Header("Special arrows (singleplayer)")]
    [SerializeField] public List<GameObject> SpecialArrows;
    [SerializeField] private GameObject fireArrowsHolder;
    [SerializeField] private GameObject IceArrowsHolder;
    [SerializeField] private GameObject TripleArrowsHolder;
    [SerializeField] private GameObject ExplodingArrowsHolder;

    public SpecialArrowsType arrowType;
    public int SpecialArrowsNumber = 0;
        
    private bool refreshQueued;
    
    [Header("Multiplayer prefabs (must have NetworkObject)")]
    [SerializeField] private NetworkObject arrowPrefab;
    [SerializeField] private NetworkObject fireboltPrefab;
    [SerializeField] private NetworkObject fireArrowPrefab;
    [SerializeField] private NetworkObject iceArrowPrefab;
    [SerializeField] private NetworkObject tripleArrowPrefab;
    [SerializeField] private NetworkObject explosiveArrowPrefab;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private readonly NetworkVariable<SpecialArrowsType> NetArrowType =
        new(SpecialArrowsType.None, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private readonly NetworkVariable<int> NetSpecialArrowsRemaining =
        new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private void Awake()
    {
        if (IsNgoRunning) return;
        ResetReferences();
        QueueRefresh();
    }
    
    public void GrantSpecialArrows(SpecialArrowsType type, int amount)
    {
        if (!IsNgoRunning)
        {
            // Singleplayer: keep your old behavior
            SpecialArrows?.Clear();
            arrowType = type;
            refillArrows(type);
            SpecialArrowsNumber = amount;
            return;
        }

        if (!IsServer) return; // server authoritative

        NetArrowType.Value = type;
        NetSpecialArrowsRemaining.Value = Mathf.Max(0, amount);
    }

    public void ArrowShoot()
    {
        if (IsNgoRunning)
        {
            if (!IsOwner) return;

            // decide which projectile to spawn based on special arrows counter/type
            ArrowShootServerRpc(target, transform.position);

            if (SpecialArrowsNumber > 0)
                SpecialArrowsNumber--;

            return;
        }

        ResetReferences();
        if (SpecialArrowsNumber == 0)
        {
            var projectile = projectiles[GetProjectile()];
            projectile.GetComponent<ProjectileDamageSource>().InitFromShooter(this.gameObject);
            projectile.GetComponent<ArrowProjectile>().SetDirection(target, transform.position);
        }
        else
        {
            var projectile = SpecialArrows[GetProjectile()];
            projectile.GetComponent<ProjectileDamageSource>().InitFromShooter(this.gameObject);
            projectile.GetComponent<ArrowProjectile>().SetDirection(target, transform.position);
            SpecialArrowsNumber--;
        }
    }

    public void MagicShoot()
    {
        if (IsNgoRunning)
        {
            if (!IsOwner) return;

            MagicShootServerRpc(target, transform.position);
            return;
        }

        ResetReferences();
        var projectile = projectiles[GetProjectile()];
        projectile.GetComponent<ProjectileDamageSource>().InitFromShooter(this.gameObject);
        projectile.GetComponent<MagicalProjectile>().SetDirection(target, transform.position);
    }
    
    
    
    public void AttackEnd()
    {
        anim.SetBool("isAttack", false);
        if (anim.GetBool("isMoving") == false) GetComponent<SpriteRenderer>().flipX = false;
        anim.ResetTrigger("AttackDown");
        anim.ResetTrigger("AttackUp");
        anim.ResetTrigger("AttackSide");
    }
    
    public enum SpecialArrowsType
    {
        None,
        FireA,
        IceA,
        TripleA,
        ExplosionA
    }

    // -------------------- Server RPCs --------------------
    [ServerRpc]
    private void ArrowShootServerRpc(Vector3 tgt, Vector3 start, ServerRpcParams rpcParams = default)
    {
        // Server decides what actually gets spawned
        var specialType = NetSpecialArrowsRemaining.Value > 0 ? NetArrowType.Value : SpecialArrowsType.None;

        if (specialType != SpecialArrowsType.None)
            NetSpecialArrowsRemaining.Value--;

        if (specialType == SpecialArrowsType.TripleA)
        {
            SpawnTripleArrowsServer(start, tgt);
            return;
        }

        NetworkObject prefab = ResolveArrowPrefabForMp(specialType);
        if (prefab == null) return;

        var projNo = Instantiate(prefab, start, Quaternion.identity);
        projNo.GetComponent<ProjectileDamageSource>()?.InitFromShooter(gameObject);

        var arrow = projNo.GetComponent<ArrowProjectile>();
        if (arrow != null) arrow.SetDirection(tgt, start);

        projNo.Spawn(true);
    }
    
    [ServerRpc]
    private void MagicShootServerRpc(Vector3 tgt, Vector3 start, ServerRpcParams rpcParams = default)
    {
        NetworkObject prefab = ResolveMagicPrefabForMp();
        if (prefab == null) return;

        var projNo = Instantiate(prefab, start, Quaternion.identity);

        projNo.GetComponent<ProjectileDamageSource>()?.InitFromShooter(this.gameObject);

        var magic = projNo.GetComponent<MagicalProjectile>();
        if (magic != null) magic.SetDirection(tgt, start);

        projNo.Spawn(true);
    }
    
    // -------------------- Helpers --------------------
    
    public void refillArrows(SpecialArrowsType arrowType)
    {
        if (arrowType == SpecialArrowsType.FireA)
        {
            Transform _fireArrowHolder = fireArrowsHolder.transform;
            foreach (Transform arrow in _fireArrowHolder)
            {
                SpecialArrows.Add(arrow.gameObject);
            }
        }
        if (arrowType == SpecialArrowsType.IceA)
        {
            Transform _iceArrowHolder = IceArrowsHolder.transform;
            foreach (Transform arrow in _iceArrowHolder)
            {
                SpecialArrows.Add(arrow.gameObject);
            }
        }
        if (arrowType == SpecialArrowsType.TripleA)
        {
            Transform _TripleArrowHolder = TripleArrowsHolder.transform;
            foreach (Transform arrow in _TripleArrowHolder)
            {
                SpecialArrows.Add(arrow.gameObject);
            }
        }
        if (arrowType == SpecialArrowsType.ExplosionA)
        {
            Transform _ExploadingArrowHolder = ExplodingArrowsHolder.transform;
            foreach (Transform arrow in _ExploadingArrowHolder)
            {
                SpecialArrows.Add(arrow.gameObject);
            }
        }
        
    }
    
    private int GetProjectile()
    {
        for (int i = 0; i < projectiles.Length; i++)
        {
            if (!projectiles[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    
    private int GetSpecialProjectile()
    {
        for (int i = 0; i < SpecialArrows.Count; i++)
            if (!SpecialArrows[i].activeInHierarchy)
                return i;
        return 0;
    }
    
    private NetworkObject ResolveMagicPrefabForMp()
    {
        return fireboltPrefab;
    }

    private NetworkObject ResolveArrowPrefabForMp(SpecialArrowsType specialType)
    {
        if (specialType == SpecialArrowsType.FireA) return fireArrowPrefab;
        if (specialType == SpecialArrowsType.IceA) return iceArrowPrefab;
        if (specialType == SpecialArrowsType.TripleA) return tripleArrowPrefab;
        if (specialType == SpecialArrowsType.ExplosionA) return explosiveArrowPrefab;
        
        return arrowPrefab;
    }
    private void ResetReferences()
    {
        if (fireArrowsHolder == null) fireArrowsHolder = GameObject.Find("FireArrowHolder");
        if (IceArrowsHolder == null) IceArrowsHolder = GameObject.Find("IceArrowHolder");
        if (TripleArrowsHolder == null) TripleArrowsHolder = GameObject.Find("TripleArrowHolder");
        if (ExplodingArrowsHolder == null) ExplodingArrowsHolder = GameObject.Find("ExploadingArrowHolder");

        if (basicProjectileHolder == null)
            basicProjectileHolder = CompareTag("Mage") ? GameObject.Find("FireboltHolder") : GameObject.Find("ArrowHolder");

        if (basicProjectileHolder == null) { QueueRefresh(); return; }

        var sources = basicProjectileHolder.GetComponentsInChildren<ProjectileDamageSource>(true);
        if (sources == null || sources.Length == 0) { QueueRefresh(); return; }

        if (projectiles == null || projectiles.Length != sources.Length)
            projectiles = new GameObject[sources.Length];

        for (int i = 0; i < sources.Length; i++)
            projectiles[i] = sources[i].gameObject;
    }

    private void QueueRefresh()
    {
        if (refreshQueued) return;
        refreshQueued = true;
        Invoke(nameof(DeferredRefresh), 0f);
    }

    private void DeferredRefresh()
    {
        refreshQueued = false;
        ResetReferences();
    }
    
    private void SpawnTripleArrowsServer(Vector3 start, Vector3 tgt)
    {
        if (arrowPrefab == null) return;

        Vector3 dir = (tgt - start);
        if (dir.sqrMagnitude < 0.0001f)
            dir = Vector3.right;

        SpawnOneArrowServer(start, dir, 0f);
        SpawnOneArrowServer(start, dir, -20f);
        SpawnOneArrowServer(start, dir, 20f);
    }

    private void SpawnOneArrowServer(Vector3 start, Vector3 baseDir, float angleDeg)
    {
        var projNo = Instantiate(arrowPrefab, start, Quaternion.identity);

        projNo.GetComponent<ProjectileDamageSource>()?.InitFromShooter(gameObject);

        Vector3 rotatedDir = Rotate2D(baseDir.normalized, angleDeg);
        Vector3 newTarget = start + rotatedDir * 10f;

        var arrow = projNo.GetComponent<ArrowProjectile>();
        if (arrow != null) arrow.SetDirection(newTarget, start);

        projNo.Spawn(true);
    }

    private static Vector3 Rotate2D(Vector3 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector3(v.x * cos - v.y * sin, v.x * sin + v.y * cos, 0f);
    }
}
