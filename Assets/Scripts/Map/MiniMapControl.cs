using UnityEngine;
using UnityEngine.InputSystem;

public class MiniMapControl : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    private InputAction abilityChoiceActionPlayer;

    [SerializeField] private GameObject MiniMapCanvas;

    void Awake()
    {
        abilityChoiceActionPlayer = actions.FindAction("MiniMap");
    }

    void Update()
    {
        if (abilityChoiceActionPlayer == null) return;
        
        if (abilityChoiceActionPlayer.WasPressedThisFrame())
        {
            bool isActive = !MiniMapCanvas.activeSelf;;
            MiniMapCanvas.SetActive(isActive);
        }
    }
}
