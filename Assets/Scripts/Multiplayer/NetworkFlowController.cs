using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkFlowController : NetworkBehaviour
{
    [Header("Scene names (must match Build Settings)")]
    [SerializeField] private string startingLocationScene = "StartingLocation";

    [Header("Class prefabs (must have NetworkObject)")]
    [SerializeField] private NetworkObject magePlayerPrefab;
    [SerializeField] private NetworkObject hunterPlayerPrefab;

    [Header("Spawn points (in StartingLocation)")]
    [SerializeField] private string spawnPointTag = "PlayerSpawn";

    private bool _spawningScheduled;
    private bool _hasTriggered = false;

    private void Start()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
        {
            Debug.Log("start log");
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
            _hasTriggered = true;
        }
    }

    private void FixedUpdate()
    {
        if (!_hasTriggered)
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
            {
                Debug.Log("fixed log");
                NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
                _hasTriggered = true;
            }
        }
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnLoadEventCompleted;
    }

    public void HostStartLobby()
    {
        if (!NetworkManager.Singleton.IsHost) return;
        
        NetworkManager.Singleton.SceneManager.LoadScene(startingLocationScene, LoadSceneMode.Single);
        
    }


    private void OnLoadEventCompleted(string sceneName, LoadSceneMode mode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (sceneName != startingLocationScene) return;

        // Only spawn once per load.
        if (_spawningScheduled) return;
        _spawningScheduled = true;

        SpawnAllPlayersInStartingLocation();
    }

    // private void SpawnAllPlayersInStartingLocation()
    // {
    //     // In NGO, one PlayerObject per client. If you already have one, consider despawning first.
    //     var clientIds = NetworkManager.Singleton.ConnectedClientsIds;
    //
    //     var spawnPoints = GameObject.FindGameObjectsWithTag(spawnPointTag);
    //     int spawnIndex = 0;
    //
    //     foreach (var clientId in clientIds)
    //     {
    //         // If already has a player object, skip.
    //         var existing = NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(clientId);
    //         if (existing != null)
    //         {
    //             // Optional: move to spawn point
    //             var rb = existing.GetComponent<Rigidbody2D>();
    //             if (rb != null && spawnPoints.Length > spawnIndex)
    //                 rb.position = spawnPoints[spawnIndex].transform.position;
    //             continue;
    //         }
    //
    //         var classId = LobbySelectionManager.ClassId.Mage;
    //         if (LobbySelectionManager.Instance != null &&
    //             LobbySelectionManager.Instance.TryGetSelectedClass(clientId, out var selected))
    //         {
    //             classId = selected;
    //         }
    //
    //         var prefab = GetPrefab(classId);
    //         var spawnPos = spawnPoints.Length > 0 ? spawnPoints[spawnIndex % spawnPoints.Length].transform.position : Vector3.zero;
    //         spawnIndex++;
    //
    //         var player = Instantiate(prefab, Vector3.zero, Quaternion.identity);
    //         player.SpawnAsPlayerObject(clientId, destroyWithScene: true);
    //     }
    // }
    
    private void SpawnAllPlayersInStartingLocation()
    {
        var clientIds = NetworkManager.Singleton.ConnectedClientsIds;
        var spawnPoints = GameObject.FindGameObjectsWithTag("PlayerSpawn");
        Debug.Log($"[{OwnerClientId}] Spawning {clientIds.Count} players");

        int spawnIndex = 0;
        foreach (var clientId in clientIds)
        {
            if (NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(clientId) != null) continue;

            byte classId = 0; // Default Mage
            if (LobbyState.Instance?.Players != null)
            {
                foreach (var p in LobbyState.Instance.Players)
                {
                    if (p.ClientId == clientId) { classId = p.ClassId; break; }
                }
            }

            var prefab = classId switch
            {
                0 => magePlayerPrefab,
                1 => hunterPlayerPrefab,
                _ => magePlayerPrefab
            };
            if (prefab == null)
            {
                Debug.LogError($"No prefab for classId={classId} client={clientId}");
                continue;
            }

            var spawnPos = spawnPoints.Length > 0 
                ? spawnPoints[spawnIndex++ % spawnPoints.Length].transform.position 
                : Vector3.zero;

            var playerObj = Instantiate(prefab, spawnPos, Quaternion.identity);
            playerObj.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
            // Debug.Log($"Spawned {clientId} ({(LobbyPlayerData.ClassId)classId}) at {spawnPos}");
        }
    }


    private NetworkObject GetPrefab(LobbySelectionManager.ClassId classId)
    {
        Debug.Log($"[LobbyState] GetPrefab called for class {classId}");
        switch (classId)
        {
            case LobbySelectionManager.ClassId.Hunter:
                return hunterPlayerPrefab;
            default:
                return magePlayerPrefab;
        }
    }
}
