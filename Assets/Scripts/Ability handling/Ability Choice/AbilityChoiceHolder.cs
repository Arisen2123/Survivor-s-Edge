using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class AbilityChoiceHolder : MonoBehaviour
{
    [Header("Singleplayer")]
    public GlobalAbilities mageAbilities;
    public GlobalAbilities hunterAbilities;

    [Header("Multiplayer")] [SerializeField]
    private AbilityDatabase abilityDb;

    private PlayerNetUnlocks netUnlocks;
    
    private List<Image> abilitySlots;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    void OnEnable()
    {
        CacheSlots();
        ClearSlots();
        if (IsNgoRunning)
        {
            PopulateMultiplayer();
        }
        else
        {
            PopulateSingleplayer();
        }
    }

    private void CacheSlots()
    {
        abilitySlots = new List<Image>(gameObject.GetComponentsInChildren<Image>(true));
        if (abilitySlots.Count > 0) abilitySlots.RemoveAt(0);
        
        abilitySlots = abilitySlots.Where(r => r.name.Contains("Ability")).OrderBy(img => int.Parse(img.name.Split(" ")[1])).ToList();
    }

    private void ClearSlots()
    {
        foreach (var slot in abilitySlots)
        {
            slot.sprite = null;
            slot.gameObject.SetActive(false);
            var dnd = slot.gameObject.GetComponentInParent<DragNDrop>();
            if (dnd != null)
            {
                dnd.ability = null;
                dnd.abilityId = 0;
                dnd.db = abilityDb;
            }
        }
    }

    private void PopulateSingleplayer()
    {
        string cls = PlayerPrefs.GetString("CurrentClass");
        IEnumerable<Ability> unlocked = Enumerable.Empty<Ability>();
        if (cls == "Mage" && mageAbilities != null) unlocked = mageAbilities.unlockedAbilities;
        else if (cls == "Hunter" && hunterAbilities != null) unlocked = hunterAbilities.unlockedAbilities;
        
        FillSlotsFromAbilities(unlocked);
    }

    private void PopulateMultiplayer()
    {
        if (abilityDb == null) return;

        var po = NetworkManager.Singleton.LocalClient.PlayerObject;
        if (po == null) return;

        if (netUnlocks == null) netUnlocks = po.GetComponent<PlayerNetUnlocks>();
        if (netUnlocks == null) return;
        
        var abilities = new List<Ability>();
        foreach (var id in netUnlocks.UnlockedIds)
        {
            var ability = abilityDb.GetAbility(id);
            if (ability != null)  abilities.Add(ability);
        }
        
        FillSlotsFromAbilities(abilities);
    }

    private void FillSlotsFromAbilities(IEnumerable<Ability> abilities)
    {
        int slotIndex = 0;

        foreach (Ability ability in abilities)
        {
            if (ability == null) continue;
            if (slotIndex >= abilitySlots.Count) break;
            
            var img =  abilitySlots[slotIndex++];
            img.gameObject.SetActive(true);
            img.sprite = ability.icon;
            
            var dnd =  img.gameObject.GetComponentInParent<DragNDrop>();
            if (dnd != null)
            {
                dnd.ability = ability;
                dnd.abilityId = ability.abilityId;
                dnd.db = abilityDb;
            }
        }
    }
}
