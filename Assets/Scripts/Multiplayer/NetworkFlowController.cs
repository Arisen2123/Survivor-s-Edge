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

    private void Start()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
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

    private void SpawnAllPlayersInStartingLocation()
    {
        // In NGO, one PlayerObject per client. If you already have one, consider despawning first.
        var clientIds = NetworkManager.Singleton.ConnectedClientsIds;

        var spawnPoints = GameObject.FindGameObjectsWithTag(spawnPointTag);
        int spawnIndex = 0;

        foreach (var clientId in clientIds)
        {
            // If already has a player object, skip.
            var existing = NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(clientId);
            if (existing != null) continue;

            var classId = LobbySelectionManager.ClassId.Mage;
            if (LobbySelectionManager.Instance != null &&
                LobbySelectionManager.Instance.TryGetSelectedClass(clientId, out var selected))
            {
                classId = selected;
            }

            var prefab = GetPrefab(classId);
            var spawnPos = spawnPoints.Length > 0 ? spawnPoints[spawnIndex % spawnPoints.Length].transform.position : Vector3.zero;
            spawnIndex++;

            var player = Instantiate(prefab, spawnPos, Quaternion.identity);
            player.SpawnAsPlayerObject(clientId, destroyWithScene: true);
        }
    }

    private NetworkObject GetPrefab(LobbySelectionManager.ClassId classId)
    {
        return classId switch
        {
            LobbySelectionManager.ClassId.Hunter => hunterPlayerPrefab,
            _ => magePlayerPrefab
        };
    }
}
