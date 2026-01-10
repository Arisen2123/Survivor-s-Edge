using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class RaidReadyZone : NetworkBehaviour
{
    [SerializeField] private string raidSceneName = "SampleScene";
    [SerializeField] private float countdownDuration = 10f;

    public NetworkVariable<float> TimeRemaining = new(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<int> ReadyCount = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<int> TotalPlayers = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private readonly HashSet<ulong> _readyClients = new();
    private bool _countdownActive;
    private bool _raidLoading;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        TotalPlayers.Value = NetworkManager.ConnectedClientsIds.Count;
        TimeRemaining.Value = countdownDuration;
    }

    private void Update()
    {
        if (!IsServer) return;
        if (_raidLoading) return;

        TotalPlayers.Value = NetworkManager.ConnectedClientsIds.Count;
        ReadyCount.Value = _readyClients.Count;

        // All players ready => instant.
        if (TotalPlayers.Value > 0 && ReadyCount.Value == TotalPlayers.Value)
        {
            StartRaidLoad();
            return;
        }

        // Timer logic
        if (_countdownActive)
        {
            TimeRemaining.Value -= Time.deltaTime;
            if (TimeRemaining.Value <= 0f)
            {
                StartRaidLoad();
                return;
            }
        }
        else
        {
            // Keep it at full duration while idle.
            TimeRemaining.Value = countdownDuration;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        var netObj = other.GetComponentInParent<NetworkObject>();
        if (netObj == null) return;

        // Optional: require Player component to avoid counting pets/projectiles.
        if (other.GetComponentInParent<Player>() == null) return; // your existing Player class [file:21]

        var clientId = netObj.OwnerClientId;
        var before = _readyClients.Count;
        _readyClients.Add(clientId);

        if (before == 0 && _readyClients.Count == 1)
        {
            _countdownActive = true;
            TimeRemaining.Value = countdownDuration;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsServer) return;

        var netObj = other.GetComponentInParent<NetworkObject>();
        if (netObj == null) return;
        if (other.GetComponentInParent<Player>() == null) return;

        var clientId = netObj.OwnerClientId;
        _readyClients.Remove(clientId);

        // If no players ready => reset timer and stop counting down.
        if (_readyClients.Count == 0)
        {
            _countdownActive = false;
            TimeRemaining.Value = countdownDuration;
        }
    }

    private void StartRaidLoad()
    {
        _raidLoading = true;
        NetworkManager.SceneManager.LoadScene(raidSceneName, LoadSceneMode.Single);
    }
}
