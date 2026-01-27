using Unity.Netcode;
using UnityEngine;

public class EnemyProjectileSync : NetworkBehaviour
{
    [SerializeField] private EnemyProjectiles[] pool;

    public void ServerFire(int poolIndex, Vector3 targetPos, Vector3 startPos, float speed)
    {
        if (!IsServer) return;
        FireClientRpc(poolIndex, targetPos, startPos, speed);
    }

    [ClientRpc]
    private void FireClientRpc(int poolIndex, Vector3 targetPos, Vector3 startPos, float speed)
    {
        if (poolIndex < 0 || poolIndex >= pool.Length) return;
        
        var projectile = pool[poolIndex];
        projectile.speed = speed;
        projectile.SetDirection(targetPos, startPos);
    }
}
