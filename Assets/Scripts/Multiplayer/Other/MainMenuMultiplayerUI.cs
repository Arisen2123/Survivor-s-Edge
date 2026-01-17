using System.Collections;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MainMenuMultiplayerUI : MonoBehaviour
{
    [SerializeField] private NetworkFlowController flow;
    [SerializeField] private LobbyUIController lobbyUI;
    
    [SerializeField] private TMP_InputField ipInput;
    [SerializeField] private TMP_InputField portInput;
    [SerializeField] private GameObject errorText;
    
    [SerializeField] private TMP_InputField portInputHost;
    
    [SerializeField] private GameObject popUp;
    private bool userRequestedLeave;
    
    private bool waitingForConnect;
    private Coroutine connectTimeoutRoutine;
    
    private bool callbacksHooked;
    private Coroutine hookRoutine;

    public void LeaveLobby()
    {
        waitingForConnect = false;
        
        if (connectTimeoutRoutine != null)
        {
            StopCoroutine(connectTimeoutRoutine);
            connectTimeoutRoutine = null;
        }
        
        if (lobbyUI != null)
            lobbyUI.HideLobby();

        if (errorText != null)
            errorText.gameObject.SetActive(false);

        if (NetworkManager.Singleton == null && !NetworkManager.Singleton.IsListening)
            return;
        
        userRequestedLeave = true;

        if (NetworkManager.Singleton.IsHost)
        {
            NetworkManager.Singleton.Shutdown();
            return;
        }

        if (NetworkManager.Singleton.IsClient)
        {
            NetworkManager.Singleton.Shutdown();
        }
    }


    private void OnEnable()
    {
        flow = GetComponent<NetworkFlowController>();
        lobbyUI = FindFirstObjectByType<LobbyUIController>(FindObjectsInactive.Include);
        
        // var inputs = FindObjectsByType<TMP_InputField>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        //
        // foreach (var input in inputs)
        // {
        //     
        // }

        var utilities = GameObject.FindGameObjectsWithTag("UI Utility");
        foreach (var utility in utilities)
        {
            if (utility.gameObject.name == "ErrorTextJoin")  errorText = utility;
            else if (utility.gameObject.name == "PopUpJoin")  popUp = utility;
            else if (utility.gameObject.name == "IPInputJoin") ipInput = utility.GetComponent<TMP_InputField>();
            else if (utility.gameObject.name == "PortInputJoin") portInput = utility.GetComponent<TMP_InputField>();
            else if (utility.gameObject.name == "PortInputHostJoin") portInputHost = utility.GetComponent<TMP_InputField>();
        }
        
        HookCallbacksOrWait();
    }

    private void OnDisable()
    {
        if (hookRoutine != null)
            StopCoroutine(hookRoutine);

        UnhookCallbacks();
    }
    
    private void HookCallbacksOrWait()
    {
        if (callbacksHooked) return;

        if (NetworkManager.Singleton != null)
        {
            HookCallbacks();
            return;
        }

        if (hookRoutine != null)
            StopCoroutine(hookRoutine);

        hookRoutine = StartCoroutine(WaitForNetworkManagerThenHook());
    }

    private IEnumerator WaitForNetworkManagerThenHook()
    {
        while (NetworkManager.Singleton == null)
            yield return null;

        HookCallbacks();
    }

    private void HookCallbacks()
    {
        if (callbacksHooked) return;
        if (NetworkManager.Singleton == null) return;

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

        callbacksHooked = true;
    }

    private void UnhookCallbacks()
    {
        if (!callbacksHooked) return;
        if (NetworkManager.Singleton == null) { callbacksHooked = false; return; }

        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;

        callbacksHooked = false;
    }
    
    public void HostDirectIP()
    {
        var transport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        ushort port = ParsePort(portInputHost.text, 7777);

        transport.SetConnectionData("0.0.0.0", port);
        NetworkManager.Singleton.StartHost();

        lobbyUI.ShowLobby();
    }

    public void JoinDirectIP()
    {
        userRequestedLeave = false;
        var transport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        ushort port = ParsePort(portInput.text, 7777);
        string ip = string.IsNullOrWhiteSpace(ipInput.text) ? "127.0.0.1" : ipInput.text;

        transport.SetConnectionData(ip, port);
        
        lobbyUI.HideLobby();
        waitingForConnect = true;
        
        bool connected = NetworkManager.Singleton.StartClient();

        if (!connected)
        {
            waitingForConnect = false;
            errorText.SetActive(true);
            return;
        }
        
        if (connectTimeoutRoutine != null) StopCoroutine(connectTimeoutRoutine);
        connectTimeoutRoutine = StartCoroutine(ConnectTimeout(5f));
        
    }
    
    private IEnumerator ConnectTimeout(float seconds)
    {
        float t = 0f;
        while (waitingForConnect && t < seconds)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        if (!waitingForConnect) yield break;

        
        waitingForConnect = false;
        errorText.SetActive(true);

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsClient)
            NetworkManager.Singleton.Shutdown();

        lobbyUI.HideLobby();
    }

    public void StartGameFromLobby()
    {
        if (!NetworkManager.Singleton.IsHost) return;
        flow.HostStartLobby();
    }

    private static ushort ParsePort(string s, ushort fallback)
        => ushort.TryParse(s, out var p) ? p : fallback;
    
    
    private void OnClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton == null) return;
        if (clientId != NetworkManager.Singleton.LocalClientId) return;
        if (!waitingForConnect) return;

        waitingForConnect = false;
        if (connectTimeoutRoutine != null) StopCoroutine(connectTimeoutRoutine);

        lobbyUI.ShowLobby();
    }

    private void OnClientDisconnected(ulong clientId)
    {
        waitingForConnect = false;

        if (clientId != NetworkManager.Singleton.LocalClientId) return;
        if (connectTimeoutRoutine != null) StopCoroutine(connectTimeoutRoutine);

        lobbyUI.HideLobby();

        if (NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            if (!userRequestedLeave && popUp != null)
            {
                popUp.SetActive(true);
            }
        }
        userRequestedLeave = false;
    }
}