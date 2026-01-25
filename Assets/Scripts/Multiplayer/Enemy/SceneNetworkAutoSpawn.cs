using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public class SceneNetworkAutoSpawn : MonoBehaviour
{
    void Start()
    {
        
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening) return;
        if (!NetworkManager.Singleton.IsServer) return;
        var no = GetComponent<NetworkObject>();
        if (!no.IsSpawned)
        {
            no.Spawn();
        }
    }
    
}
