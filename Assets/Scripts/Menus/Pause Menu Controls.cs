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
    
    private string menuSceneName = "MainMenu";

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
        actions.FindActionMap("UI").Enable();
        actions.FindActionMap("Player").Disable();

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }
        var roots = FindObjectsByType<PersistentNetworkRoot>(FindObjectsSortMode.None);

        foreach (var root in roots)
        {
            Destroy(root.gameObject);
        }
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
}
