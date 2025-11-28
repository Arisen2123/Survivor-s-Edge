using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UnlockAbility : MonoBehaviour, IPointerClickHandler
{
    public List<GameObject> previousSlots;
    private GlobalAbilities abilityList;
    private Ability ability;
    private UnlockSlot slot;

    void Start()
    {
        slot = GetComponentInParent<UnlockSlot>();
        if (PlayerPrefs.GetString("CurrentClass") == "Mage")
        {
            abilityList = slot.mageAbilities;
        }
        else if (PlayerPrefs.GetString("CurrentClass") == "Hunter")
        {
            abilityList = slot.hunterAbilities;
        }
        
        ability = slot.ability;
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        bool contains = false;
        foreach (GameObject previousSlot in previousSlots)
        {
            if (previousSlot == null) return;

            if (abilityList.unlockedAbilities.Contains(previousSlot.GetComponent<UnlockSlot>().ability))
            {
                contains = true;
            }
        }
        if (contains) abilityList.UnlockAbility(ability);
    }
}
