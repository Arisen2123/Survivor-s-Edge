using TMPro;
using Unity.Netcode;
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
            
            bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
            if (ngoRunning && abilityHolder != null && abilityHolder.abilityDb != null)
            {
                var po = NetworkManager.Singleton.LocalClient.PlayerObject;
                var netAbilities = po != null ? po.GetComponent<PlayerNetAbilities>() : null;

                int slotIndex = slotNumber - 1;
                int abilityId = netAbilities != null ? netAbilities.GetSlot(slotIndex) : 0;
                ability = abilityId == 0 ? null : abilityHolder.abilityDb.GetAbility(abilityId);
                return;
            }
            
            //SP fallback
            if (abilityHolder != null && abilityHolder.m_abilities != null &&
                slotNumber - 1 >= 0 && slotNumber - 1 < abilityHolder.m_abilities.abilities.Count)
            {
                ability = abilityHolder.m_abilities.abilities[slotNumber - 1];
            }
        }
        else if (GetComponent<UnlockSlot>() != null)
        {
            ability = GetComponent<UnlockSlot>().ability;
        }
    }
}
