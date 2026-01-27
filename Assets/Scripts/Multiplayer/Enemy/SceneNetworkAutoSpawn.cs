using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NetworkObject))]
public class SceneNetworkAutoSpawn : NetworkBehaviour
{
    private string originalSceneName;

    void Awake()
    {
        originalSceneName = SceneManager.GetActiveScene().name;
    }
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

    public override void OnNetworkSpawn()
    {
        NetworkManager.SceneManager.OnLoadEventCompleted += OnLoadCompleted;
    }
    
    public override void OnNetworkDespawn()
    {
        NetworkManager.SceneManager.OnLoadEventCompleted -= OnLoadCompleted;
    }

    public void OnLoadCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (originalSceneName != sceneName)
        {
            if (!IsServer) return;
            NetworkObject.Despawn(true);
        }
    }
}
