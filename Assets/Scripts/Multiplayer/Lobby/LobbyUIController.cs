
using TMPro;
using Unity.Netcode;
using UnityEngine;

public sealed class LobbyUIController : MonoBehaviour
{
    private bool _hooked;
    private float _refreshTimer;
    
    [Header("UI root")]
    [SerializeField] private GameObject lobbyRoot; // MultiplayerLobby panel itself

    [Header("Slots in display order")]
    [SerializeField] private LobbySlotUI[] slots; // size 4

    [Header("Nickname input (from EnterIP panel)")]
    [SerializeField] private TMP_InputField nicknameInput; // your "Nickname input"
    
    [SerializeField] private TMP_InputField hostNicknameInput;

    private void OnEnable()
    {
        _hooked = false;
        StartCoroutine(HookWhenReady());
    }

    private System.Collections.IEnumerator HookWhenReady()
    {
        while (!_hooked)
        {
            if (LobbyState.Instance != null &&
                LobbyState.Instance.NetworkObject != null &&
                LobbyState.Instance.NetworkObject.IsSpawned)
            {
                LobbyState.Instance.Players.OnListChanged += OnLobbyChanged;
                _hooked = true;

                Refresh();       // initial draw (important)
                PushMyNickname(); // send nickname once connected
                yield break;
            }
            yield return null;
        }
    }

    private void OnDisable()
    {
        if (LobbyState.Instance != null)
            LobbyState.Instance.Players.OnListChanged -= OnLobbyChanged;
    }
    
    private void OnClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton == null) return;
        if (clientId != NetworkManager.Singleton.LocalClientId) return;

        // Now it's safe to submit nickname.
        PushMyNickname();
    }

    private void Update()
    {
        if (!_hooked) return;
        _refreshTimer += Time.unscaledDeltaTime;
        if (_refreshTimer > 0.5f)
        {
            _refreshTimer = 0f;
            Refresh();
        }
    }
    
    private void TryHook()
    {
        if (LobbyState.Instance == null) return;

        LobbyState.Instance.Players.OnListChanged += OnLobbyChanged;
        Refresh();

        // Push nickname once connected (safe if called multiple times).
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsClient)
            PushMyNickname();
    }

    private void Unhook()
    {
        if (LobbyState.Instance == null) return;
        LobbyState.Instance.Players.OnListChanged -= OnLobbyChanged;
    }

    private void OnLobbyChanged(Unity.Netcode.NetworkListEvent<LobbyPlayerData> _)
    {
        Debug.Log("Lobby list changed, refreshing UI");
        Refresh();
    }

    public void ShowLobby()
    {
        lobbyRoot.SetActive(true);
        Refresh();
        PushMyNickname();
    }

    public void HideLobby()
    {
        lobbyRoot.SetActive(false);
    }

    public void PushMyNickname()
    {
        if (LobbyState.Instance == null) return;
        if (NetworkManager.Singleton == null) return;
        if (!NetworkManager.Singleton.IsClient) return;

        string nick;
        // var nick = nicknameInput != null && !string.IsNullOrWhiteSpace(nicknameInput.text)
        //     ? nicknameInput.text.Trim()
        //     : "Player";
        if (nicknameInput != null && !string.IsNullOrWhiteSpace(nicknameInput.text))
        {
            nick = nicknameInput.text.Trim();
        }
        else if (hostNicknameInput != null && !string.IsNullOrWhiteSpace(hostNicknameInput.text))
        {
            nick = hostNicknameInput.text.Trim();
        }
        else
        {
            nick = "Player";
        }

        // FixedString32Bytes max is 32 bytes; keep it short
        if (nick.Length > 16) nick = nick.Substring(0, 16);

        LobbyState.Instance.SubmitNicknameServerRpc(nick);
    }

    private void Refresh()
    {
        foreach (var s in slots) s.BindEmpty();
        if (LobbyState.Instance == null) return;

        var list = LobbyState.Instance.Players; // join order (append order) [web:76]
        for (int i = 0; i < slots.Length && i < list.Count; i++)
        {
            var p = list[i];
            slots[i].BindPlayer(p.ClientId, p.Nickname.ToString(), p.ClassId);
        }
    }
}
