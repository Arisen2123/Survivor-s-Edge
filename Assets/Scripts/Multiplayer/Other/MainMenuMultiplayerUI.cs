using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public sealed class MainMenuMultiplayerUI : MonoBehaviour
{
    [SerializeField] private NetworkFlowController flow;
    [SerializeField] private LobbyUIController lobbyUI;
    
    [SerializeField] private TMP_InputField ipInput;
    [SerializeField] private TMP_InputField portInput;

    public void HostDirectIP()
    {
        var transport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        ushort port = ParsePort(portInput.text, 7777);

        transport.SetConnectionData("0.0.0.0", port);
        NetworkManager.Singleton.StartHost();

        lobbyUI.ShowLobby(); // stay in menu lobby
    }

    public void JoinDirectIP()
    {
        var transport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        ushort port = ParsePort(portInput.text, 7777);
        string ip = string.IsNullOrWhiteSpace(ipInput.text) ? "127.0.0.1" : ipInput.text;

        transport.SetConnectionData(ip, port);
        NetworkManager.Singleton.StartClient();

        lobbyUI.ShowLobby();
    }

    public void StartGameFromLobby()
    {
        if (!NetworkManager.Singleton.IsHost) return;
        flow.HostStartLobby(); // NOW load StartingLocation via NGO
    }

    private static ushort ParsePort(string s, ushort fallback)
        => ushort.TryParse(s, out var p) ? p : fallback;
}