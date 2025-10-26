using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityChoiceHolder : MonoBehaviour
{
    public GlobalAbilities abilities;
    private List<Image> abilitySlots;
    
    void OnEnable()
    {
        abilitySlots = new List<Image>(gameObject.GetComponentsInChildren<Image>(true));
        abilitySlots.RemoveAt(0);
        abilitySlots = abilitySlots.FindAll(r => r.name.Contains("Ability"));
        abilitySlots.Sort((a, b) =>
        {
            int numA = int.Parse(a.name.Split(" ")[1]);
            int numB = int.Parse(b.name.Split(" ")[1]);
            return numA.CompareTo(numB);
        });

        foreach (Image abilitySlot in abilitySlots)
        {
            abilitySlot.sprite = null;
        }

        foreach (Ability ability in abilities.unlockedAbilities)
        {
            foreach (Image slot in abilitySlots)
            {
                if (slot.sprite == null)
                {
                    slot.gameObject.SetActive(true);
                    slot.sprite = ability.icon;
                    slot.gameObject.GetComponentInParent<DragNDrop>().ability = ability;
                    break;
                }
                
            }
        }
        
    }
    
    private void Start()
    {
       
    }
}
