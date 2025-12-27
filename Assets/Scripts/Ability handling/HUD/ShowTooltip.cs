using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShowTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Ability ability;
    private int slotNumber;
    private AbilityHolder abilityHolder;

    void Start()
    {
        RefreshReferences();
    }

    void OnDisable()
    {
        if (TooltipManager.Instance == null) return;
        
        TooltipManager.Instance?.HideTooltip();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ability == null) return;
        if (TooltipManager.Instance == null) return;
        
        TooltipManager.Instance?.ShowTooltip(ability);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipManager.Instance == null) return;
        
        TooltipManager.Instance?.HideTooltip();
    }
    
    public void RefreshReferences()
    {
        if (GetComponent<DragNDrop>() != null)
        {
            ability = GetComponent<DragNDrop>().ability;
        }
        else if (GetComponent<AbilitySlot>() != null)
        {
            abilityHolder = GetComponent<AbilitySlot>().abilityHolder;
            slotNumber = GetComponent<AbilitySlot>().slotNumber;
            if (abilityHolder == null || slotNumber == null) return;
            
            if (abilityHolder.m_abilities.abilities[slotNumber - 1] != null)
            {
                ability = abilityHolder.m_abilities.abilities[slotNumber - 1];
            }
            // ability = GetComponent<AbilitySlot>().newAbility;
        }
        else if (GetComponent<UnlockSlot>() != null)
        {
            ability = GetComponent<UnlockSlot>().ability;
        }
    }
}
