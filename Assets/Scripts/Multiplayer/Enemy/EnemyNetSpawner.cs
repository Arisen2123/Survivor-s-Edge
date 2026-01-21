using Unity.Netcode;
using UnityEngine;

public class EnemyNetSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject enemyRangePrefab;
    [SerializeField] private NetworkObject enemyMeleePrefab;
    
    private GameObject[] spawnPointsRange;
    private GameObject[] spawnPointsMelee;

    private void Awake()
    {
        spawnPointsRange = GameObject.FindGameObjectsWithTag("EnemySpawn");
        spawnPointsMelee = GameObject.FindGameObjectsWithTag("EnemySpawnMelee");
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        foreach (var spawnPoint in spawnPointsRange)
        {
            if (spawnPoint == null) continue;
            var no = Instantiate(enemyRangePrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
            no.Spawn();
        }

        foreach (var spawnPoint in spawnPointsMelee)
        {
            if (spawnPoint == null) continue;
            var no = Instantiate(enemyMeleePrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
            no.Spawn();
        }
    }
}
