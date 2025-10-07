using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuControls : MonoBehaviour
{
    public GameObject controlsKeyboard;
    public GameObject controlsMouse;
    public GameObject Player;
    
    public InputAction pauseActionUI;
    public InputAction pauseActionPlayer;
    public InputAction pauseActionPlayerMouse;
    
    public GameObject pauseMenuObj;
    public GameObject pauseOptionsObj;
    public InputActionAsset inputActionAsset;

    public void PauseResume()
    {
        pauseMenuObj.SetActive(false);
        inputActionAsset.FindActionMap("UI").Enable();
        inputActionAsset.FindActionMap("Player").Enable();
    }

    public GameObject pauseControlsObj;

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
        var rebinds = inputActionAsset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebinds);
        PlayerPrefs.Save();
    }

    public void HandleDropdown(int value)
    {
        if (value == 0)
        {
            Player.GetComponent<Movement>().enabled = true;
            Player.GetComponent<PlayerMouseControll>().enabled = false;
            controlsKeyboard.SetActive(true);
            controlsMouse.SetActive(false);
        }
        else if (value == 1)
        {
            Player.GetComponent<Movement>().enabled = false;
            Player.GetComponent<PlayerMouseControll>().enabled = true;
            controlsKeyboard.SetActive(false);
            controlsMouse.SetActive(true);
        }
    }
    
    private void Awake()
    {
        pauseActionPlayerMouse = inputActionAsset.FindAction("Player(Mouse)/Pause");
        pauseActionPlayer = inputActionAsset.FindAction("Player/Pause");
        pauseActionUI = inputActionAsset.FindAction("UI/Pause");
    }

    private void Update()
    {
        if (pauseActionUI == null || pauseActionPlayer == null || pauseActionPlayerMouse == null) return;
        if (pauseActionPlayer.WasPressedThisFrame())
        {
            inputActionAsset.FindActionMap("Player").Disable();
            inputActionAsset.FindActionMap("UI").Enable();
            pauseMenuObj.SetActive(true);
        }
        else if (pauseActionUI.WasReleasedThisFrame())
        {
            inputActionAsset.FindActionMap("UI").Disable();
            
            inputActionAsset.FindActionMap("Player").Enable();
        }
        
    }
}
