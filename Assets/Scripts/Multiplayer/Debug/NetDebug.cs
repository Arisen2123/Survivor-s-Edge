using Unity.Netcode;
using UnityEngine;

public class NetDebug : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        Debug.Log($"[EnemyNetDebug] Spawned. IsServer={IsServer} IsClient={IsClient} Id={NetworkObjectId} Name={name}");
    }
}
