using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ResetHUDAbilities : MonoBehaviour
{
    public HUDAbilities mageHUDAbilities;
    public HUDAbilities hunterHUDAbilities;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    public void ResetAbilities()
    {
        if (IsNgoRunning)
        {
            var po = NetworkManager.Singleton.LocalClient?.PlayerObject;
            if (po == null) return;

            var netAbilities = po.GetComponent<PlayerNetAbilities>();
            if (netAbilities == null) return;

            netAbilities.RequestReset();
            return;
        }

        ResetSingleplayer();
    }
    
    private void ResetSingleplayer()
    {
        var player = FindFirstObjectByType<Player>();
        if (player == null) return;

        var holder = player.GetComponent<AbilityHolder>();
        if (holder != null && holder.m_abilities != null && holder.m_abilities.abilities != null)
        {
            for (int i = 0; i < holder.m_abilities.abilities.Count; i++)
            {
                var ability = holder.m_abilities.abilities[i];
                if (ability != null)
                {
                    ability.state = Ability.AbilityState.ready;
                    ability.currentCooldownTime = 0f;
                    
                    ability.cooldownText = null;
                    ability.slotMask = null;
                }

                holder.m_abilities.abilities[i] = null;
            }
        }

        if (player.CompareTag("Mage") && mageHUDAbilities != null)
        {
            for (int i = 0; i < mageHUDAbilities.abilities.Count; i++) mageHUDAbilities.abilities[i] = null;
        }
        else if (player.CompareTag("Hunter") && hunterHUDAbilities != null)
        {
            for (int i = 0; i < hunterHUDAbilities.abilities.Count; i++) hunterHUDAbilities.abilities[i] = null;
        }
        
        var hudRoot = player.ResourceLevel.transform;
        const int SlotCount = 6;

        for (int slot = 1; slot <= SlotCount; slot++)
        {
            var slotRoot = hudRoot.Find($"HUD Background/Spellslots/Spell Slot {slot}");
            if (slotRoot == null) continue;

            var images = slotRoot.GetComponentsInChildren<Image>(true);
            var mask = images.FirstOrDefault(img => img.name == "SpellCooldownMask");
            var icon = images.FirstOrDefault(img => img.name == "Spell Icon");

            if (icon != null)
            {
                icon.sprite = null;
                icon.gameObject.SetActive(false);
            }

            if (mask != null)
                mask.fillAmount = 0f;

            var cdTextTr = hudRoot.Find($"HUD Background/Spellslots/Spell Slot {slot}/Spell Cooldown Slot/Spell Cooldown Text");
            var cdText = cdTextTr != null ? cdTextTr.GetComponentInChildren<TMP_Text>(true) : null;
            if (cdText != null)
                cdText.text = string.Empty;
            
            var abilitySlot = slotRoot.GetComponent<AbilitySlot>();
            if (abilitySlot != null)
                abilitySlot.newAbility = null;
        }
        
        foreach (var tooltip in FindObjectsByType<ShowTooltip>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            tooltip.RefreshReferences();
    }
}
