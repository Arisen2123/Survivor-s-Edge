using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject controlsKeyboard;
    public GameObject controlsMouse;

    public GameObject optionsObj;
    public GameObject controlsObj;

    public InputActionAsset actions;

    // private string singleplayerSceneName = "SingleplayerScene";
    private string singleplayerSceneName = "SampleScene";
    
    private string m_ControlScheme;

    public void Awake()
    {
        actions.FindActionMap("UI").Enable();
    }

    void OnDestroy()
    {
        if (String.IsNullOrEmpty(PlayerPrefs.GetString("ControlScheme")))
        {
            PlayerPrefs.SetString("ControlScheme", "Keyboard");
        }
    }
    
    public void Controls()
    {
        optionsObj.SetActive(false);
        controlsObj.SetActive(true);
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
    
    public void DiscardChanges()
    {
        var rebinds = PlayerPrefs.GetString("rebinds");
        
        if (actions.SaveBindingOverridesAsJson() != PlayerPrefs.GetString("rebinds"))
        {
            actions.LoadBindingOverridesFromJson(rebinds);
        }
    }

    public void StartSingleplayer()
    {
        actions.FindActionMap("UI").Disable();
        actions.FindActionMap("Player").Enable();
        SceneManager.LoadScene(singleplayerSceneName);
    }
}
