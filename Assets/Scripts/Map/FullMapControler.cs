using UnityEngine;
using UnityEngine.InputSystem;

public class FullMapControler : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    private InputAction FullMapActionPlayer;
    private InputAction FullMapActionUI;

    [SerializeField] private GameObject MapUI;

    void Awake()
    {
        FullMapActionPlayer = actions.FindAction("Player/FullMap");
        FullMapActionUI = actions.FindAction("UI/FullMap");
    }

    void Update()
    {
        if (FullMapActionUI == null || FullMapActionPlayer == null) return;
        
        if (FullMapActionPlayer.WasPressedThisFrame() && !MapUI.activeSelf)
        {
            actions.FindActionMap("Player").Disable();
            actions.FindActionMap("UI").Enable();
            MapUI.SetActive(true);
        }
        else if (FullMapActionUI.WasPressedThisFrame() && MapUI.activeSelf)
        {
            actions.FindActionMap("Player").Enable();
            actions.FindActionMap("UI").Disable();
            MapUI.SetActive(false);
        }
    }
}
