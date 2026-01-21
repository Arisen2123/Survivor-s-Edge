using Unity.Netcode;
using UnityEngine;

public class EnemyNetSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject enemyPrefab;
    private GameObject[] spawnPoints;

    private void Awake()
    {
        spawnPoints = GameObject.FindGameObjectsWithTag("EnemySpawn");
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        foreach (var spawnPoint in spawnPoints)
        {
            if (spawnPoint == null) continue;
            var no = Instantiate(enemyPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
            no.Spawn();
        }
    }
}
