using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Samples.RebindUI;
using UnityEngine.SceneManagement;

public class PauseMenuControls : NetworkBehaviour
{
    public GameObject Player;
    
    public InputAction pauseActionUI;
    public InputAction pauseActionPlayer;
    
    [SerializeField] private GameObject pauseMenuObj;
    [SerializeField] private GameObject pauseOptionsObj;
    [SerializeField] private GameObject pauseControlsObj;
    [SerializeField] private GameObject pauseSettingsObj;
    [SerializeField] private GameObject pauseGameOptionsObj;
    [SerializeField] private GameObject confirmUnsavedObj;
    [SerializeField] private GameObject confirmPopUpObj;
    
    public InputActionAsset actions;
    
    [SerializeField] private string menuSceneName = "MainMenu";

    private bool userRequestedReturn;
    private bool hostEndingSession;
    private bool callbacksHooked;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private void OnEnable()
    {
        TryHookCallbacks();
    }

    private void OnDisable()
    {
        UnhookCallbacks();
    }

    private void TryHookCallbacks()
    {
        if (callbacksHooked) return;
        if (NetworkManager.Singleton == null) return;

        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
        callbacksHooked = true;
    }

    private void UnhookCallbacks()
    {
        if (!callbacksHooked) return;
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;

        callbacksHooked = false;
    }

    public void PauseResume()
    {
        pauseOptionsObj.SetActive(true);
        pauseMenuObj.SetActive(false);
        actions.FindActionMap("UI").Disable();
        actions.FindActionMap("Player").Enable();
    }
    public void ExitGame()
    {
        Application.Quit();
    }

    public void SaveControls()
    {
        var rebinds = actions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebinds);
        PlayerPrefs.Save();
    }

    public void CheckControls()
    {
        if (actions.SaveBindingOverridesAsJson() != PlayerPrefs.GetString("rebinds"))
        {
            confirmUnsavedObj.SetActive(true);
        }
    }

    public void ReturnToMenu()
    {
        if (!IsNgoRunning)
        {
            DisconnectReason.LocalUserInitiated = true;
            SceneManager.LoadScene(menuSceneName);
            return;
        }

        DisconnectReason.LocalUserInitiated = true;
        
        if (NetworkManager.Singleton.IsHost)
        {
            StartCoroutine(HostReturnEveryoneToMenuThenShutdown());
            LateJoinBlocker.ServerResetRaidStarted();
        }
        else
        {
            StartCoroutine(ClientReturnToMenuRoutine());
        }
    }

    private IEnumerator ClientReturnToMenuRoutine()
    {
        actions?.FindActionMap("UI")?.Enable();
        actions?.FindActionMap("Player")?.Disable();

        var nm = NetworkManager.Singleton;
        if (nm != null && nm.IsListening)
            nm.Shutdown();

        float t = 0f;
        while (nm != null && nm.IsListening && t < 2f)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        NetworkCleanupUtility.DestroyNetworkPersistents();
        SceneManager.LoadScene(menuSceneName);
    }
    
    private IEnumerator HostReturnEveryoneToMenuThenShutdown()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) yield break;

        // Tell all clients except host to load menu locally
        var rpc = FindFirstObjectByType<SessionReturnToMenuRpc>(FindObjectsInactive.Exclude);
        if (rpc != null && rpc.IsSpawned)
        {
            // Target everyone except host
            var targets = new List<ulong>();
            foreach (var id in nm.ConnectedClientsIds)
                if (id != nm.LocalClientId) targets.Add(id);

            var rpcParams = new ClientRpcParams
            {
                Send = new ClientRpcSendParams { TargetClientIds = targets }
            };

            rpc.ReturnToMenuClientRpc(rpcParams);
        }

        // Give the RPC a moment to flush out before shutting down transport
        yield return null;
        yield return null;
        
        nm.Shutdown();
        
        float t = 0f;
        while (nm.IsListening && t < 6f)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        NetworkCleanupUtility.DestroyNetworkPersistents();
        DisconnectReason.LocalUserInitiated = true;
        SceneManager.LoadScene(menuSceneName);
        
    }

    public void DiscardChanges()
    {
        var rebinds = PlayerPrefs.GetString("rebinds");
        
        if (actions.SaveBindingOverridesAsJson() != PlayerPrefs.GetString("rebinds"))
        {
            actions.LoadBindingOverridesFromJson(rebinds);
        }
    }
    
    private void Awake()
    {
        pauseActionPlayer = actions.FindAction("Player/Pause");
        pauseActionUI = actions.FindAction("UI/Pause");
    }

    private void LateUpdate()
    {
        if (pauseActionUI == null || pauseActionPlayer == null) return;
        
        
        if (pauseActionPlayer.WasPressedThisFrame())
        {
            actions.FindActionMap("Player").Disable();
            actions.FindActionMap("UI").Enable();
            pauseMenuObj.SetActive(true);
        }
        else if (pauseActionUI.WasPressedThisFrame())
        {
            if (actions.SaveBindingOverridesAsJson() != PlayerPrefs.GetString("rebinds"))
            {
                if (!confirmUnsavedObj.activeSelf) confirmUnsavedObj.SetActive(true);
                return;
            }
            
            if (pauseSettingsObj.activeSelf)
            {
                pauseSettingsObj.SetActive(false);
                pauseOptionsObj.SetActive(true);
                return;
            }
            
            if (pauseControlsObj.activeSelf)
            {
                pauseControlsObj.SetActive(false);
                pauseSettingsObj.SetActive(true);
                return;
            }
            
            if (pauseGameOptionsObj.activeSelf)
            {
                pauseGameOptionsObj.SetActive(false);
                pauseSettingsObj.SetActive(true);
                return;
            }
            
            if (confirmPopUpObj.activeSelf)
            {
                confirmPopUpObj.SetActive(false);
                pauseOptionsObj.SetActive(true);
                return;
            }
            
            if (pauseOptionsObj.activeSelf)
            {
                ResetPauseMenu();
                PauseResume();
                return;
            }
        }
        // 
    }

    private void OnClientDisconnected(ulong clientId)
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        if (clientId != nm.LocalClientId) return;

        if (!nm.IsServer && DisconnectReason.LocalUserInitiated)
        {
            DisconnectReason.LocalUserInitiated = false;
        }

        if (nm.IsServer) return;

        NetworkCleanupUtility.DestroyNetworkPersistents();
        if (SceneManager.GetActiveScene().name != menuSceneName)
            SceneManager.LoadScene(menuSceneName);
    }
    
    private IEnumerator ShutdownAndWait(NetworkManager nm, float timeoutSeconds = 2.0f)
    {
        if (nm != null && nm.IsListening)
            nm.Shutdown();

        float t = 0f;
        while (nm != null && nm.IsListening && t < timeoutSeconds)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private void ResetPauseMenu()
    {
        pauseMenuObj.SetActive(true);
        pauseOptionsObj.SetActive(true);
        pauseControlsObj.SetActive(false);
        pauseSettingsObj.SetActive(false);
        pauseGameOptionsObj.SetActive(false);
        confirmUnsavedObj.SetActive(false);
        confirmPopUpObj.SetActive(false);
    }

}
