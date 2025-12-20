using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public sealed class LobbyState : NetworkBehaviour
{
    public static LobbyState Instance { get; private set; }

    public NetworkList<LobbyPlayerData> Players { get; private set; }

    private void Awake()
    {
        Debug.Log($"[LobbyState] Awake instance={GetInstanceID()}");
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Players = new NetworkList<LobbyPlayerData>();
    }

    public override void OnNetworkSpawn()
    {
        Debug.Log($"[LobbyState] OnNetworkSpawn IsServer={IsServer} IsClient={IsClient} NetId={NetworkObjectId} IsSpawned={NetworkObject.IsSpawned}");
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
        }

        if (!IsServer) return;

        // Ensure host entry exists
        UpsertPlayer(NetworkManager.Singleton.LocalClientId, new FixedString32Bytes("Host"), 0);
    }

    public override void OnNetworkDespawn()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnected;
        }
    }

    private void HandleClientConnected(ulong clientId)
    {
        if (!IsServer) return;
        UpsertPlayer(clientId, new FixedString32Bytes("Player"), 0);
    }

    private void HandleClientDisconnected(ulong clientId)
    {
        if (!IsServer) return;
        RemovePlayer(clientId);
    }

    [ServerRpc(RequireOwnership = false)]
    public void SubmitNicknameServerRpc(FixedString32Bytes nickname, ServerRpcParams rpcParams = default)
    {
        var sender = rpcParams.Receive.SenderClientId;
        var safe = nickname;
        if (safe.Length == 0) safe = new FixedString32Bytes("Player");
        UpdateNickname(sender, safe);
    }

    [ServerRpc(RequireOwnership = false)]
    public void SubmitClassServerRpc(byte classId, ServerRpcParams rpcParams = default)
    {
        var sender = rpcParams.Receive.SenderClientId;
        UpdateClass(sender, classId);
        Debug.Log($"ServerRpc class from {sender} -> {classId}");
        
    }

    private void UpsertPlayer(ulong clientId, FixedString32Bytes nickname, byte classId)
    {
        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId != clientId) continue;
            Players[i] = new LobbyPlayerData { ClientId = clientId, Nickname = nickname, ClassId = classId };
            return;
        }

        Players.Add(new LobbyPlayerData { ClientId = clientId, Nickname = nickname, ClassId = classId });
    }

    private void UpdateNickname(ulong clientId, FixedString32Bytes nickname)
    {
        Debug.Log($"UpdateNickname from {clientId} -> {nickname}");
        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId != clientId) continue;
            
            var p = Players[i];
            p.Nickname = nickname;
            Debug.Log($"ServerNickname for {clientId} -> {p.Nickname}");
            Players[i] = p;
            Debug.Log($"ServerNickname for {clientId} -> {Players[i].Nickname} after change");
            return;
        }
    }

    private void UpdateClass(ulong clientId, byte classId)
    {
        Debug.Log($"[LobbyState] Server updated list entry; Players.Count={Players.Count}");
        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId != clientId) continue;
            var p = Players[i];
            p.ClassId = classId;
            Players[i] = p;
            return;
        }
        
    }

    private void RemovePlayer(ulong clientId)
    {
        for (int i = Players.Count - 1; i >= 0; i--)
            if (Players[i].ClientId == clientId)
                Players.RemoveAt(i);
    }
    
    
}
