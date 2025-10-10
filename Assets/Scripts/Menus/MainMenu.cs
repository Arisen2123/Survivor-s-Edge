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

    public void MenuReturn()
    {
        controlsObj.SetActive(false);
        optionsObj.SetActive(true);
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

    public void HandleDropdown(int value)
    {
        if (value == 0)
        {
            m_ControlScheme = "Keyboard";
            controlsKeyboard.SetActive(true);
            controlsMouse.SetActive(false);
        }
        else if (value == 1)
        {
            m_ControlScheme = "Mouse";
            controlsKeyboard.SetActive(false);
            controlsMouse.SetActive(true);
        }
        
        PlayerPrefs.SetString("ControlScheme", m_ControlScheme);
    }

    public void StartSingleplayer()
    {
        Debug.Log("Starting singleplayer");
        actions.FindActionMap("UI").Disable();
        actions.FindActionMap("Player").Enable();
        SceneManager.LoadScene(singleplayerSceneName);
    }
}
