using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NetworkObject))]
public class NetworkPlayerRespawn : NetworkBehaviour
{
    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 20f;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private string respawnPointTag = "PlayerSpawn";

    [Header("Stat penalty (server)")]
    [SerializeField] private int vitLossOnDeath = 1;
    [SerializeField] private int strLossOnDeath = 1;
    [SerializeField] private int dexLossOnDeath = 1;
    [SerializeField] private int intLossOnDeath = 1;
    [SerializeField] private int critLossOnDeath = 1;

    [Header("Soft-despawn (disable across all clients)")]
    [SerializeField] private Behaviour[] disableWhenDead;
    [SerializeField] private Collider2D[] collidersToDisable;
    [SerializeField] private Renderer[] renderersToDisable;

    public NetworkVariable<bool> IsAlive =
        new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private PlayerNetStats stats;
    private Coroutine respawnRoutine;
    private bool awaitingRespawnClick;
    
    private EndRunUI EndRunUI;

    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private ClientRpcParams OwnerOnlyRpcParams =>
        new()
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new[] { OwnerClientId }
            }
        };

    private void Awake()
    {
        stats = GetComponent<PlayerNetStats>();

        if (respawnPoint == null && !string.IsNullOrWhiteSpace(respawnPointTag))
        {
            var sp = GameObject.FindWithTag(respawnPointTag);
            if (sp != null) respawnPoint = sp.transform;
        }

        EndRunUI = FindAnyObjectByType<EndRunUI>(FindObjectsInactive.Include);
    }
    
    public override void OnNetworkSpawn()
    {
        if (NetworkManager != null && NetworkManager.SceneManager != null)
            NetworkManager.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
    }

    public override void OnNetworkDespawn()
    {
        if (NetworkManager != null && NetworkManager.SceneManager != null)
            NetworkManager.SceneManager.OnLoadEventCompleted -= OnLoadEventCompleted;
    }

    private void OnLoadEventCompleted(string sceneName, LoadSceneMode mode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (respawnPoint == null && !string.IsNullOrWhiteSpace(respawnPointTag))
        {
            var sp = GameObject.FindWithTag(respawnPointTag);
            if (sp != null) respawnPoint = sp.transform;
        }
        
        if (!IsServer) return;
        
        if (!IsAlive.Value)
        {
            if (respawnRoutine != null)
            {
                StopCoroutine(respawnRoutine);
                respawnRoutine = null;
            }
            
            ServerDoRespawn();
        }
    }
    
    public void ServerOnDied()
    {
        if (!IsNgoRunning) return;
        
        if (IsServer)
        {
            if (!IsAlive.Value) return;

            IsAlive.Value = false;
            awaitingRespawnClick = true;
            
            // Hide/disable this player for everyone (your "SetActive(false)" effect)
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            // rb.linearVelocity = Vector2.zero;
            SetAvatarActiveClientRpc(false);

            // Show UI only for the owning client (also starts spectate locally)
            ShowDeathUiClientRpc(OwnerOnlyRpcParams);
        
            ShowGameSummaryClientRpc(OwnerOnlyRpcParams);
        }
    }
    
    public void RequestRespawnFromUI()
    {
        if (!IsOwner || !IsNgoRunning) return;
        RequestRespawnServerRpc();
    }

    [ServerRpc]
    private void RequestRespawnServerRpc(ServerRpcParams rpcParams = default)
    {
        if (!IsServer) return;
        if (!awaitingRespawnClick) return;
        awaitingRespawnClick = false;

        ApplyDeathStatPenalty_Server();

        if (respawnRoutine != null)
            StopCoroutine(respawnRoutine);

        respawnRoutine = StartCoroutine(RespawnCountdown_Server());
    }

    private IEnumerator RespawnCountdown_Server()
    {
        int t = Mathf.CeilToInt(respawnDelay);
        while (t > 0)
        {
            UpdateRespawnTimerClientRpc(t, OwnerOnlyRpcParams);
            yield return new WaitForSeconds(1f);
            t--;
        }

        ServerDoRespawn();
    }

    private void ApplyDeathStatPenalty_Server()
    {
        if (!IsServer) return;
        if (stats == null) stats = GetComponent<PlayerNetStats>();
        if (stats == null) return;

        stats.Vitality.Value = Mathf.Max(0, stats.Vitality.Value - vitLossOnDeath);
        stats.Strength.Value = Mathf.Max(0, stats.Strength.Value - strLossOnDeath);
        stats.Agility.Value = Mathf.Max(0, stats.Agility.Value - dexLossOnDeath);
        stats.Intelligence.Value = Mathf.Max(0, stats.Intelligence.Value - intLossOnDeath);
        stats.CriticalChance.Value = Mathf.Max(0, stats.CriticalChance.Value - critLossOnDeath);

        stats.ServerRecomputeDerivedMax();
    }

    private void ServerDoRespawn()
    {
        if (!IsServer) return;
        
        if (stats != null)
        {
            stats.Shield.Value = 0;
            stats.Health.Value = stats.MaxHealth.Value;
            stats.Mana.Value = stats.MaxMana.Value;
        }

        
        if (respawnPoint != null)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.None;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            GetComponent<NetworkTransform>().Teleport(respawnPoint.position, Quaternion.identity, transform.lossyScale);
        }
        IsAlive.Value = true;

        // Re-enable for everyone
        SetAvatarActiveClientRpc(true);

        // Hide UI only for owner (and exit spectate locally)
        HideDeathUiClientRpc(OwnerOnlyRpcParams);
    }

    [ClientRpc]
    private void ShowDeathUiClientRpc(ClientRpcParams rpcParams = default)
    {
        if (!IsOwner) return;

        var ui = Object.FindFirstObjectByType<MultiplayerDeathUI>(FindObjectsInactive.Include);
        if (ui != null) ui.Show(this);

        var spectate = GetComponent<MultiplayerSpectatorCamera>();
        if (spectate != null) spectate.EnterSpectator();
    }

    [ClientRpc]
    private void HideDeathUiClientRpc(ClientRpcParams rpcParams = default)
    {
        if (!IsOwner) return;

        var spectate = GetComponent<MultiplayerSpectatorCamera>();
        if (spectate != null) spectate.ExitSpectator();

        var ui = Object.FindFirstObjectByType<MultiplayerDeathUI>(FindObjectsInactive.Include);
        if (ui != null) ui.OnRespawnFinished();
    }

    [ClientRpc]
    private void UpdateRespawnTimerClientRpc(int secondsLeft, ClientRpcParams rpcParams = default)
    {
        if (!IsOwner) return;

        var ui = Object.FindFirstObjectByType<MultiplayerDeathUI>(FindObjectsInactive.Include);
        if (ui != null) ui.SetTimer(secondsLeft);
    }

    [ClientRpc]
    private void SetAvatarActiveClientRpc(bool active)
    {
        if (renderersToDisable != null)
            foreach (var r in renderersToDisable)
                if (r != null) r.enabled = active;

        if (collidersToDisable != null)
            foreach (var c in collidersToDisable)
                if (c != null) c.enabled = active;

        if (disableWhenDead != null)
            foreach (var b in disableWhenDead)
                if (b != null) b.enabled = active;
    }

    [ClientRpc]
    private void ShowGameSummaryClientRpc(ClientRpcParams rpcParams = default)
    {
        if (EndRunUI == null) EndRunUI = FindAnyObjectByType<EndRunUI>(FindObjectsInactive.Include);
        if (EndRunUI != null)
        {
            EndRunUI.isDefeat = true;
            EndRunUI.gameObject.SetActive(true);
        }
    }
}
