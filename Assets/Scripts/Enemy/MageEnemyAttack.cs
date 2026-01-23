using Unity.Netcode;
using UnityEngine;

public class MageEnemyAttack : NetworkBehaviour
{
    [Header("Singleplayer pool")]
    [SerializeField] private GameObject[] projectiles;
    
    [Header("Multiplayer prefabs (must have NetworkObject)")]
    [SerializeField] private NetworkObject enemyBoltPrefab;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    public void PoisonMagicProjectile()
    {
        Vector3 target = GetComponent<MageEnemyFSM>().playerPosition;

        if (!IsNgoRunning)
        {
           GameObject poisonBolt = PoisonboltPool.poisonBoltHolder.GetPoisonbolt();
           if (poisonBolt is null) return;
            poisonBolt.GetComponent<EnemyProjectiles>().SetDirection(target, transform.position);
            return;
        }

        if (!IsOwner) return;
        
        EnemyShootServerRpc(target, transform.position);
    }
    
    [ServerRpc]
    private void EnemyShootServerRpc(Vector3 tgt, Vector3 start, ServerRpcParams rpcParams = default)
    {
        if (enemyBoltPrefab == null) return;
        
        var projNo = Instantiate(enemyBoltPrefab, start, Quaternion.identity);
        
        var proj = projNo.GetComponent<EnemyProjectiles>();
        if (proj != null) proj.SetDirection(tgt, start);
        
        projNo.Spawn(true);
    }
}
