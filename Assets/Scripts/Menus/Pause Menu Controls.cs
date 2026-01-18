using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Samples.RebindUI;
using UnityEngine.SceneManagement;

public class PauseMenuControls : MonoBehaviour
{
    public GameObject Player;
    
    public InputAction pauseActionUI;
    public InputAction pauseActionPlayer;
    public InputAction pauseActionPlayerMouse;
    
    [SerializeField] private GameObject pauseMenuObj;
    [SerializeField] private GameObject pauseOptionsObj;
    [SerializeField] private GameObject pauseControlsObj;
    [SerializeField] private GameObject pauseSettingsObj;
    [SerializeField] private GameObject pauseGameOptionsObj;
    [SerializeField] private GameObject confirmUnsavedObj;
    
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
        pauseMenuObj.SetActive(false);
        actions.FindActionMap("UI").Enable();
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
        {
            nm.Shutdown();
            yield return null;
        }

        NetworkCleanupUtility.DestroyNetworkPersistents();
        yield return null;

        SceneManager.LoadScene(menuSceneName);
    }
    
    private IEnumerator HostReturnEveryoneToMenuThenShutdown()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) yield break;

        nm.SceneManager.LoadScene(menuSceneName, LoadSceneMode.Single);
        
        yield return new WaitForSecondsRealtime(0.5f);

        nm.Shutdown();
        NetworkCleanupUtility.DestroyNetworkPersistents();

        if (SceneManager.GetActiveScene().name != menuSceneName)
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
        pauseActionPlayerMouse = actions.FindAction("Player(Mouse)/Pause");
        pauseActionPlayer = actions.FindAction("Player/Pause");
        pauseActionUI = actions.FindAction("UI/Pause");
    }

    private void Update()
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
                confirmUnsavedObj.SetActive(true);
            }
            else if (pauseSettingsObj.activeSelf)
            {
                pauseSettingsObj.SetActive(false);
                pauseOptionsObj.SetActive(true);
            }
            else if (pauseControlsObj.activeSelf)
            {
                pauseControlsObj.SetActive(false);
                pauseSettingsObj.SetActive(true);
            }
            else if (pauseGameOptionsObj.activeSelf)
            {
                pauseGameOptionsObj.SetActive(false);
                pauseSettingsObj.SetActive(true);
            }
            else
            {
                PauseResume();
                pauseOptionsObj.SetActive(true);
            }
        }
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

}
