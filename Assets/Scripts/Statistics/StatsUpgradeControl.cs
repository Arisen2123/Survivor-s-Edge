using UnityEngine;
using UnityEngine.InputSystem;

public class StatsUpgradeControl : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    private InputAction abilityChoiceActionPlayer;

    [SerializeField] private GameObject StatsUpgadeUI;

    void Awake()
    {
        abilityChoiceActionPlayer = actions.FindAction("StatsUpgrade");
    }

    void Update()
    {
        if (abilityChoiceActionPlayer == null) return;
        
        if (abilityChoiceActionPlayer.WasPressedThisFrame())
        {
            StatsUpgadeUI.SetActive(true);
        }
    }
}
