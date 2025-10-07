using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuControls : MonoBehaviour
{
    public InputAction pauseActionUI;
    public InputAction pauseActionPlayer;
    
    public GameObject pauseMenu_obj;
    public GameObject pauseOptions_obj;
    public InputActionAsset inputActionAsset;

    public void pauseResume()
    {
        pauseMenu_obj.SetActive(false);
        inputActionAsset.FindActionMap("UI").Enable();
        inputActionAsset.FindActionMap("Player").Enable();
    }

    public GameObject pauseControls_obj;

    public void pauseControls()
    {
        pauseOptions_obj.SetActive(false);
        pauseControls_obj.SetActive(true);
    }

    public void pauseMenuReturn()
    {
        pauseControls_obj.SetActive(false);
        pauseOptions_obj.SetActive(true);
    }

    public void exitGame()
    {
        Application.Quit();
    }

    public void saveControls()
    {
        var rebinds = inputActionAsset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebinds);
        PlayerPrefs.Save();
    }

    private void Awake()
    {  
        pauseActionPlayer = inputActionAsset.FindAction("Player/Pause");
        pauseActionUI = inputActionAsset.FindAction("UI/Pause");
    }

    private void Update()
    {
        if (pauseActionUI == null || pauseActionPlayer == null) return;
        if (pauseActionPlayer.WasPressedThisFrame())
        {
            inputActionAsset.FindActionMap("Player").Disable();
            inputActionAsset.FindActionMap("UI").Enable();
            pauseMenu_obj.SetActive(true);
        }
        else if (pauseActionUI.WasReleasedThisFrame())
        {
            inputActionAsset.FindActionMap("UI").Disable();
            inputActionAsset.FindActionMap("Player").Enable();
            pauseMenu_obj.SetActive(false);
        }
        
    }
}
