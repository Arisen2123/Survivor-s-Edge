using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu]
public class ChainLightining : Ability
{
    public GameObject lightningEffectPrefab;
    public float maxJumpDistance = 5f;
    public int maxJumps = 2;
    public LayerMask enemyLayer;
    public LayerMask wallLayer;
    public int baseDamage;
    public AttackStats.AttackEffectType effects;
    public AttackStats.DamageType DamageTypeScale;

    private PlayerNetStats netStats;

    private Coroutine chainCoroutine;

    public override bool CanActivate(GameObject parent)
    {
        Transform first = FindNearestTarget(parent.transform.position, null);
        return first != null;
    }

    public override void Activate(GameObject parent)
    {
        RefundMana(parent);
        
        parent.GetComponent<MonoBehaviour>().StartCoroutine(ChainLightningRoutine(parent.transform));
    }
    
    private int DamageCalculation(int multiplier)
    {
        int damageScale = 0;
        if (IsMultiplayer())
        {
            switch (DamageTypeScale)
            {
                case AttackStats.DamageType.Inteligent:
                    if (netStats != null) damageScale = netStats.Intelligence.Value;
                    break;
                case AttackStats.DamageType.Dexterity:
                    if (netStats != null) damageScale = netStats.Agility.Value;
                    break;
                default:
                    damageScale = 1;
                    break;
            }
            if (netStats == null) damageScale = 1;
        }
        else
        {
            switch (DamageTypeScale)
            {
                case AttackStats.DamageType.Inteligent:
                    if (netStats != null) damageScale = spStats.baseInt;
                    break;
                case AttackStats.DamageType.Dexterity:
                    if (netStats != null) damageScale = spStats.baseDex;
                    break;
                default:
                    damageScale = 1;
                    break;
            }
            if (spStats == null) damageScale = 1;
        }
        
        return baseDamage + ((baseDamage * damageScale) / 5) * multiplier;
    }
    
    public AttackStats.AttackData MagicalDamage(int multiplier)
    {
        return new AttackStats.AttackData()
        {
            damage = DamageCalculation(multiplier),
            effects = effects,
            DamageTypeScale = DamageTypeScale
        };
    }

    private IEnumerator ChainLightningRoutine(Transform caster)
    {
        netStats = caster.GetComponent<PlayerNetStats>();
        
        ProjectileDamageSource dmgSource = caster.GetComponent<ProjectileDamageSource>();
        if (dmgSource == null)
            dmgSource = caster.gameObject.AddComponent<ProjectileDamageSource>();
        dmgSource.InitFromShooter(caster.gameObject);
        
        Transform initialTarget = FindNearestTarget(caster.position, null);

        if (initialTarget == null)
        {
            yield break;
        }

        HashSet<Transform> hitTargets = new HashSet<Transform>();
        Transform currentTarget = initialTarget;
        Vector2 fromPosition = caster.position;
        int jumps = 0;
        
        while (currentTarget != null && jumps <= maxJumps && remainingActiveTime >= 0)
        {
            SpawnLightningEffect(fromPosition, currentTarget.position, jumps, caster);

            yield return new WaitForSeconds(0.05f);
            
            Vector2 previousPosition = currentTarget.position;

            if (!hitTargets.Contains(currentTarget))
            {
                InterfaceDamageable.IDamageable enemy = currentTarget.gameObject.GetComponent<InterfaceDamageable.IDamageable>();
                enemy.TakeHit(MagicalDamage(jumps+1), dmgSource);
            }
            
            hitTargets.Add(currentTarget);
            
            currentTarget = FindNearestTarget(currentTarget.position, hitTargets);
            
            fromPosition = previousPosition;
            jumps++;
        }
    }

    private Transform FindNearestTarget(Vector2 position, HashSet<Transform> excludeTargets)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, maxJumpDistance, enemyLayer);
        
        Transform nearestTarget = null;
        float minDistance = float.MaxValue;

        foreach (var hit in hits)
        {
            if (excludeTargets != null && excludeTargets.Contains(hit.transform)) continue;
            
            if (!HasLineOfSight(position,hit.transform.position)) continue;

            float distance = Vector2.Distance(position, hit.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestTarget = hit.transform;
            }
        }
        return nearestTarget;
    }

    private void SpawnLightningEffect(Vector2 start, Vector2 end, int jumps, Transform caster)
    {
        if (!IsMultiplayer())
        {
            if (lightningEffectPrefab == null) return;

            var effect = Instantiate(lightningEffectPrefab);
        
            Vector2 direction = end - start;
            float distance = direction.magnitude;
        
            effect.transform.position = start + direction * 0.5f;
        
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            effect.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        
            SpriteRenderer renderer = effect.GetComponent<SpriteRenderer>();
            if (renderer != null && renderer.sprite != null)
            {
                float spriteWidth = renderer.sprite.bounds.size.x;
                float scaleFactor = distance / spriteWidth;
                effect.transform.localScale = new Vector3(scaleFactor, 1f, 1f);
            }
        
            Destroy(effect,0.15f*maxJumps);
            return;
        }

        var netCaster = caster.GetComponent<MageAbilityNetCaster>();
        if (netCaster != null && netCaster.IsServer)
        {
            netCaster.ServerCastChainLightning(start, end);
        }

    }

    private bool HasLineOfSight(Vector2 start, Vector2 end)
    {
        RaycastHit2D hit = Physics2D.Linecast(start, end, wallLayer);
        return hit.collider == null;
    }
}
