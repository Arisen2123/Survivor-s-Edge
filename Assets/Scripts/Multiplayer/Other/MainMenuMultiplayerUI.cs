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
    
    [Header("Status Label")]
    [SerializeField] private GameObject errorText;
    [SerializeField] private TMP_Text errorTextLabel;
    [SerializeField] private Color statusColor = Color.white;
    [SerializeField] private Color errorColor = Color.red;
    
    [SerializeField] private TMP_InputField portInputHost;
    
    [SerializeField] private GameObject popUp;
    private bool userRequestedLeave;
    
    private bool waitingForConnect;
    private Coroutine connectTimeoutRoutine;
    
    private bool callbacksHooked;
    private Coroutine hookRoutine;
    
    private void OnEnable()
    {
        ReinitializeMenuUi();
    }
    
    private void Awake()
    {
        // Ensure we always get a callback when the menu scene loads
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDisable()
    {
        if (hookRoutine != null)
            StopCoroutine(hookRoutine);

        UnhookCallbacks();
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenu") return; // or menuSceneName serialized field

        // Force the same setup you currently do in OnEnable
        ReinitializeMenuUi();
    }

    private void ReinitializeMenuUi()
    {
        flow = GetComponent<NetworkFlowController>();
        lobbyUI = FindFirstObjectByType<LobbyUIController>(FindObjectsInactive.Include);

        // var utilities = GameObject.FindGameObjectsWithTag("UI Utility");
        
        foreach (var t in GameObject.Find("Pause Menu").GetComponentsInChildren<Transform>(true))
        {
            if (t.gameObject.name == "ErrorTextJoin")  errorText = t.gameObject;
            else if (t.gameObject.name == "PopUp")  popUp = t.gameObject;
            else if (t.gameObject.name == "IPInputJoin") ipInput = t.gameObject.GetComponent<TMP_InputField>();
            else if (t.gameObject.name == "PortInputJoin") portInput = t.gameObject.GetComponent<TMP_InputField>();
            else if (t.gameObject.name == "PortInputHostJoin") portInputHost = t.gameObject.GetComponent<TMP_InputField>();
            if (t.gameObject.name == "ErrorTextJoin")
            {
                errorText = t.gameObject;
                if (errorTextLabel == null)
                    errorTextLabel = errorText.GetComponentInChildren<TMP_Text>(true);
            }
        }

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            if (popUp != null)
                popUp.SetActive(!DisconnectReason.LocalUserInitiated);
        }
        
        DisconnectReason.Reset();
        
        HookCallbacksOrWait();
    }
    
    public void LeaveLobby()
    {
        DisconnectReason.LocalUserInitiated = true;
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
        errorText.SetActive(true);
        ShowStatus("Connecting.. 0.0s");
        
        bool connected = NetworkManager.Singleton.StartClient();

        if (!connected)
        {
            waitingForConnect = false;
            ShowError("Error has occured: StartClient() returned false.");
            return;
        }
        
        if (connectTimeoutRoutine != null) StopCoroutine(connectTimeoutRoutine);
        connectTimeoutRoutine = StartCoroutine(ConnectTimeout(5f));
        
    }

    public void StartGameFromLobby()
    {
        if (!NetworkManager.Singleton.IsHost) return;
        flow.HostStartLobby();
    }

    
    
    // ------------------- Helpers -------------------
    
    private void ShowStatus(string msg)
    {
        if (errorText != null) errorText.SetActive(true);
        if (errorTextLabel != null)
        {
            errorTextLabel.color = statusColor;
            errorTextLabel.text = msg;
        }
    }

    private void ShowError(string msg)
    {
        if (errorText != null) errorText.SetActive(true);
        if (errorTextLabel != null)
        {
            errorTextLabel.color = errorColor;
            errorTextLabel.text = msg;
        }
    }

    private void HideStatus()
    {
        if (errorText != null) errorText.SetActive(false);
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
    
    private void OnClientDisconnected(ulong clientId)
    {
        bool wasConnecting = waitingForConnect;
        waitingForConnect = false;

        if (NetworkManager.Singleton == null) return;
        if (clientId != NetworkManager.Singleton.LocalClientId) return;

        if (connectTimeoutRoutine != null) StopCoroutine(connectTimeoutRoutine);

        lobbyUI.HideLobby();

        if (NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            if (!userRequestedLeave)
            {
                if (wasConnecting)
                {
                    ShowError("Connection refused: Raid has already started.");
                    if (popUp != null) popUp.SetActive(false);
                    return;
                }

                ShowError("Error has occured: Host terminated the session (or connection lost).");
                if (popUp != null) popUp.SetActive(true);
            }
            else
            {
                HideStatus();
            }
        }

        userRequestedLeave = false;
    }
    private void OnClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton == null) return;
        if (clientId != NetworkManager.Singleton.LocalClientId) return;
        if (!waitingForConnect) return;

        waitingForConnect = false;
        if (connectTimeoutRoutine != null) StopCoroutine(connectTimeoutRoutine);

        HideStatus();
        lobbyUI.ShowLobby();
    }
    
    private static ushort ParsePort(string s, ushort fallback)
        => ushort.TryParse(s, out var p) ? p : fallback;
    
    private IEnumerator ConnectTimeout(float seconds)
    {
        float t = 0f;
        while (waitingForConnect && t < seconds)
        {
            t += Time.unscaledDeltaTime;
            ShowStatus($"Connecting.. {t:0.0}s");
            yield return null;
        }

        if (!waitingForConnect) yield break;

        
        waitingForConnect = false;
        ShowError("Error has occured: Connection timed out.");
        // errorText.SetActive(true);

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsClient)
            NetworkManager.Singleton.Shutdown();

        lobbyUI.HideLobby();
    }
    
  
}