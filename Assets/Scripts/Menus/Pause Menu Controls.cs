using TMPro;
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
    
    public GameObject pauseMenuObj;
    public GameObject pauseOptionsObj;
    public GameObject pauseControlsObj;
    public GameObject confirmUnsavedObj;
    
    public InputActionAsset actions;
    
    private string menuSceneName = "MainMenu";

    public void PauseResume()
    {
        pauseMenuObj.SetActive(false);
        actions.FindActionMap("UI").Enable();
        actions.FindActionMap("Player").Enable();
    }


    public void PauseControls()
    {
        pauseOptionsObj.SetActive(false);
        pauseControlsObj.SetActive(true);
    }

    public void PauseMenuReturn()
    {
        pauseControlsObj.SetActive(false);
        pauseOptionsObj.SetActive(true);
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
        // confirmUnsavedObj.SetActive(false);
        // pauseControlsObj.SetActive(false);
        // pauseOptionsObj.SetActive(true);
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
        SceneManager.LoadScene(menuSceneName);
    }

    public void DiscardChanges()
    {
        var rebinds = PlayerPrefs.GetString("rebinds");
        
        if (actions.SaveBindingOverridesAsJson() != PlayerPrefs.GetString("rebinds"))
        {
            actions.LoadBindingOverridesFromJson(rebinds);
        }
        // confirmUnsavedObj.SetActive(false);
        //
        // pauseControlsObj.SetActive(false);
        // pauseOptionsObj.SetActive(true);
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
            else if (pauseControlsObj.activeSelf)
            {
                pauseControlsObj.SetActive(false);
                pauseOptionsObj.SetActive(true);
            }
            else
            {
                PauseResume();
                pauseOptionsObj.SetActive(true);
                pauseControlsObj.SetActive(false);
            }
        }
        
    }
}
