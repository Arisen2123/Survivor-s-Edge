using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ChainLightining : Ability
{
    public GameObject lightningEffectPrefab;
    public float maxJumpDistance = 5f;
    public int maxJumps = 2;
    public LayerMask enemyLayer;
    public LayerMask wallLayer;

    private Coroutine chainCoroutine;

    public override void Activate(GameObject parent)
    {
        parent.GetComponent<MonoBehaviour>().StartCoroutine(ChainLightningRoutine(parent.transform));
    }

    private IEnumerator ChainLightningRoutine(Transform caster)
    {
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
            Debug.Log(currentTarget.name);
            SpawnLightningEffect(fromPosition, currentTarget.position, jumps);
            
            
            // ApplyDamage(currentTarget.gameObject);

            hitTargets.Add(currentTarget);
            
            yield return new WaitForSeconds(0.05f);
            
            Vector2 previousPosition = currentTarget.position;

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
            if (!hit.CompareTag("Enemy")) continue;
            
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

    private void SpawnLightningEffect(Vector2 start, Vector2 end, int jumps)
    {
        Debug.Log("Spawning lightning effect");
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
            float spriteWidth = renderer.sprite.bounds.size.x; // in world units
            float scaleFactor = distance / spriteWidth; // compute required scale
            effect.transform.localScale = new Vector3(scaleFactor, 1f, 1f);
        }
        // Vector3 scale = effect.transform.localScale;
        // scale.x = distance;
        // effect.transform.localScale = scale;

        effect.GetComponent<basicMagicalDamage>().baseDamage += (jumps+1) * 5;
        
        Destroy(effect,0.15f*maxJumps);
    }

    private bool HasLineOfSight(Vector2 start, Vector2 end)
    {
        RaycastHit2D hit = Physics2D.Linecast(start, end, wallLayer);
        return hit.collider == null;
    }

    private void ApplyDamage(GameObject target)
    {
        
    }
}
