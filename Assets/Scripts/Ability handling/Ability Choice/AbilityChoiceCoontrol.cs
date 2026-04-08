using UnityEngine;
using UnityEngine.InputSystem;

public class AbilityChoiceCoontrol : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    private InputAction abilityChoiceActionPlayer;
    private InputAction abilityChoiceActionUI;

    [SerializeField] private GameObject abilityChoiceObj;

    void Awake()
    {
        abilityChoiceActionPlayer = actions.FindAction("Player/AbilityChoice");
        abilityChoiceActionUI = actions.FindAction("UI/AbilityChoice");
    }

    void Update()
    {
        if (abilityChoiceActionUI == null || abilityChoiceActionPlayer == null) return;
        
        if (abilityChoiceActionPlayer.WasPressedThisFrame() && !abilityChoiceObj.activeSelf)
        {
            actions.FindActionMap("Player").Disable();
            actions.FindActionMap("UI").Enable();
            abilityChoiceObj.SetActive(true);
        }
        else if (abilityChoiceActionUI.WasPressedThisFrame() && abilityChoiceObj.activeSelf)
        {
            actions.FindActionMap("Player").Enable();
            actions.FindActionMap("UI").Disable();
            abilityChoiceObj.SetActive(false);
        }
    }
}
