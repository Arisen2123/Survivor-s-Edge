using UnityEngine;

public static class HomingTargeting
{
    public static bool TryGetClosestTarget(Vector2 origin, float range, LayerMask enemyLayer, Transform self,
        out Transform target)
    {
        target = null;
        Collider2D[] targets = Physics2D.OverlapCircleAll(origin, range, enemyLayer);
        
        Transform closestTarget = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < targets.Length; i++)
        {
            Transform t = targets[i].transform;
            if (t == null) continue;
            
            float sqr = ((Vector2)t.position - origin).sqrMagnitude;
            if (sqr < closestDistance)
            {
                closestDistance = sqr;
                closestTarget = t;
            }
        }
        
        target = closestTarget;
        return target != null;
    }
}
