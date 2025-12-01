using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbilityHolder : MonoBehaviour
{
    public InputActionAsset inputActions;
    
    private Player m_Player;
    private Transform m_HUDRoot;
    private Image m_SpellSlotMask;
    private TMP_Text m_SpellCooldownText;
    
    private Image m_SpellIcon;
    
    public Ability ability1;
    public Ability ability2;
    public Ability ability3;
    public Ability ability4;
    public Ability ability5;
    public Ability ability6;
    public List<Ability> m_abilities;

    void Awake()
    {
        m_abilities = new List<Ability> {ability1, ability2, ability3, ability4, ability5, ability6};
        
        int abilityCounter = 0;
        foreach (Ability ability in m_abilities)
        {
            abilityCounter++;
            if (ability == null) continue;
            
            ability.useAbilityAction = inputActions.FindAction($"Spell Slot {abilityCounter}");
            if (ability.useAbilityAction != null) ability.useAbilityAction.Enable();
            ability.currentCooldownTime = 0;
        }
    }

    public void Start()
    {
        int abilityCounter = 0;
        m_Player = FindFirstObjectByType<Player>();
        if (m_Player == null || m_Player.ResourceLevel == null) return;
        
        m_HUDRoot = m_Player.ResourceLevel.transform;
        if (m_HUDRoot == null) return;
        foreach (var ability in m_abilities)
        {
            abilityCounter++;
            // if (ability == null) continue;
            
            var slotRoot = m_HUDRoot.Find($"HUD Background/Spellslots/Spell Slot {abilityCounter}");
            if (slotRoot == null) continue;
            
            var abilitySlot = slotRoot.GetComponent<AbilitySlot>();
            if (abilitySlot != null) abilitySlot.newAbility = ability;
            
            var images = slotRoot.GetComponentsInChildren<Image>(true);
            var mask = images.FirstOrDefault(i => i.name == "SpellCooldownMask");
            var icon = images.FirstOrDefault(i => i.name == "Spell Icon");

            TMP_Text cooldownText = null;
            var cooldownTextTr = m_HUDRoot.Find(
                $"HUD Background/Spellslots/Spell Slot {abilityCounter}/Spell Cooldown Slot/Spell Cooldown Text");
            if (cooldownTextTr != null)
                cooldownText = cooldownTextTr.GetComponentInChildren<TMP_Text>();

            
            if (icon != null)
            {
                icon.sprite = null;
                icon.gameObject.SetActive(false);
            }
            if (cooldownText != null)
                cooldownText.text = string.Empty;

            
            if (ability == null) continue;

            // powiąż ability z UI
            ability.cooldownText = cooldownText;
            ability.slotMask = mask;
            ability.SetIcon(icon);
            ability.state = Ability.AbilityState.ready;
        }
    }
    
    void Update()
    {
        foreach (var ability in m_abilities)
        {
            if (ability == null) continue;
            switch (ability.state)
            {
                case Ability.AbilityState.ready:
                    if (ability.cooldownText == null || ability.slotMask == null) continue;
                    
                    Debug.Log(ability.cooldownText);
                    ability.cooldownText.text = "Ready";
                    if (ability.useAbilityAction.WasPressedThisFrame())
                    {
                        // Debug.Log("Ability was pressed");
                        if (m_Player.playerMana.value >= ability.manaCost)
                        {
                            m_Player.playerMana.value -= ability.manaCost;
                            ability.state = Ability.AbilityState.active;
                            ability.remainingActiveTime = ability.activeTime;
                            ability.Activate(gameObject);
                        }
                        
                    }
                    break;
                case Ability.AbilityState.active:
                    if (ability.remainingActiveTime > 0)
                    {
                        ability.remainingActiveTime -= Time.deltaTime;
                    }
                    else
                    {
                        ability.state = Ability.AbilityState.cooldown;
                        ability.currentCooldownTime = ability.cooldownTime;
                        ability.Deactivate(gameObject);
                    }
                    break;
                case Ability.AbilityState.cooldown:
                    
                    if (ability.currentCooldownTime > 0)
                    {
                        ability.currentCooldownTime -= Time.deltaTime;
                        var remainingTime = (int)ability.currentCooldownTime+1;
                        ability.cooldownText.text = remainingTime + "s";
                    }
                    else
                    {
                        ability.state = Ability.AbilityState.ready;
                    }
                    break;
            }
            if (ability.currentCooldownTime >= 0)
            {
                ability.slotMask.fillAmount = ability.currentCooldownTime / ability.cooldownTime;
            }
        }
        
    }
    
}
