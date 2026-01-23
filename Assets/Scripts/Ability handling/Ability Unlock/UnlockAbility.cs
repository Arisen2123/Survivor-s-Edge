using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UnlockAbility : MonoBehaviour, IPointerClickHandler
{
    public List<GameObject> previousSlots;
    private GlobalAbilities abilityList;
    private Ability ability;
    private UnlockSlot slot;
    private PlayerExperience playerExperience;
    
    private PlayerNetUnlocks netUnlocks;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    void Start()
    {
        slot = GetComponentInParent<UnlockSlot>();
        ability = slot.ability;
        
        if (!IsNgoRunning)
        {
            playerExperience = GameObject.Find("Player").GetComponent<Player>().playerExperience;
            
            if (PlayerPrefs.GetString("CurrentClass") == "Mage")
            {
                abilityList = slot.mageAbilities;
            }
            else if (PlayerPrefs.GetString("CurrentClass") == "Hunter")
            {
                abilityList = slot.hunterAbilities;
            }
            return;
        }

        var po = NetworkManager.Singleton.LocalClient?.PlayerObject;
        if (po != null) netUnlocks = po.GetComponent<PlayerNetUnlocks>();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("OnPointerClick");
        
        bool hasNoPrereqs = previousSlots == null || previousSlots.Count == 0;
        
        bool prereqOk = hasNoPrereqs;

        foreach (var prevoiusSlot in previousSlots)
        {
            if (prevoiusSlot == null) continue;
            var prev = prevoiusSlot.GetComponent<UnlockSlot>();
            if (prev == null || prev.ability == null) continue;

            if (!IsNgoRunning)
            {
                if (abilityList != null && abilityList.unlockedAbilities.Contains(prev.ability))
                {
                    prereqOk = true;
                }
            }
            else
            {
                if (netUnlocks != null && netUnlocks.HasUnlocked(prev.ability.abilityId))
                {
                    prereqOk = true;
                }
            }
        }
        
        Debug.Log("prereqOk: " + prereqOk);

        if (!prereqOk) return;

        if (!IsNgoRunning)
        {
            if (playerExperience == null || abilityList == null) return;
            if (ability.abilityPointCost > playerExperience.abilityPoints) return;
                
            playerExperience.abilityPoints -=  ability.abilityPointCost;
            abilityList.UnlockAbility(ability);
        }
        else
        {
            Debug.Log("prereqOk: " + prereqOk);
            if (netUnlocks == null) return;
            netUnlocks.TryUnlockServerRpc(ability.abilityId);
        }
    }
}
