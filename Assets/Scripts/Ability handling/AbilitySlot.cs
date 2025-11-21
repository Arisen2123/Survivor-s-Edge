using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class AbilitySlot : MonoBehaviour, IDropHandler
{
    [HideInInspector] public AbilityHolder abilityHolder;
    public Ability newAbility;
    public InputActionAsset actions;
    [HideInInspector] public int slotNumber;

    void Awake()
    {
        abilityHolder = GameObject.Find("Player").GetComponent<AbilityHolder>();
        slotNumber = int.Parse(gameObject.name.Split(" ")[2]);
    }
    
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            newAbility = eventData.pointerDrag.GetComponent<DragNDrop>().ability;
            newAbility.state = Ability.AbilityState.active;
            for (int i = 1; i <= 6; i++)
            {
                if (i == slotNumber)
                {
                    if (!abilityHolder.m_abilities.Contains(newAbility))
                    {
                        newAbility.useAbilityAction = actions.FindAction($"Spell Slot {i}");
                        if (newAbility.useAbilityAction != null) newAbility.useAbilityAction.Enable();
                        // if (newAbility.currentCooldownTime < 0) newAbility.currentCooldownTime = 0;
                        newAbility.currentCooldownTime = 0;
                        abilityHolder.m_abilities[i-1] = newAbility;
                    }
                    abilityHolder.Start();
                    gameObject.GetComponent<ShowTooltip>().RefreshReferences();
                    break;
                }
            }
        }
    }
}
