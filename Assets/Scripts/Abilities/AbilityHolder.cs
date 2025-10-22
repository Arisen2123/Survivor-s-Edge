using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbilityHolder : MonoBehaviour
{
    public InputActionAsset inputActions;
    // private InputAction m_UseAbilityAction;
    
    private Player m_Player;
    private Transform m_HUDRoot;
    private Image m_SpellSlotMask;
    private TMP_Text m_SpellCooldownText;
    private float m_ActiveDurationTime;
    
    // private float m_CooldownTime;
    // private float activeTime;
    // private float m_CurrentCooldown;
    // private int spellSlot;
    
    public Ability ability1;
    public Ability ability2;
    public Ability ability3;
    public Ability ability4;
    public Ability ability5;
    public Ability ability6;
    public Ability ability7;
    List<Ability> m_abilities;

    void Awake()
    {
        m_abilities = new List<Ability> {ability1, ability2, ability3, ability4, ability5, ability6, ability7};
        
        int abilityCounter = 0;
        foreach (Ability ability in m_abilities)
        {
            abilityCounter++;
            if (ability == null) continue;
            
            ability.useAbilityAction = inputActions.FindAction($"Spell Slot {abilityCounter}");
            if (ability.useAbilityAction != null) ability.useAbilityAction.Enable();
            ability.currentCooldownTime = 0;
        }
        // spellSlot = ability.assignedSlot;
        
        
    }

    void Start()
    {
        int abilityCounter = 0;
        m_Player = FindFirstObjectByType<Player>();
        if (m_Player == null || m_Player.ResourceLevel == null) return;
        
        m_HUDRoot = m_Player.ResourceLevel.transform;
        if (m_HUDRoot == null) return;
        foreach (var ability in m_abilities)
        {
            abilityCounter++;
            if (ability == null) continue;
            
            var slotRoot = m_HUDRoot.Find($"HUD Background/Spellslots/Spell Slot ({abilityCounter})");
            
            m_SpellSlotMask = slotRoot ? slotRoot.GetComponentsInChildren<Image>(true)
                    .FirstOrDefault(i => i.name == "SpellCooldownMask")
                : null;
            
            var cooldownTextPath = $"HUD Background/Spellslots/Spell Slot ({abilityCounter})/Spell Cooldown Slot/Spell Cooldown Text";
            var cooldownTextTr = m_HUDRoot.Find(cooldownTextPath);
            if (cooldownTextTr != null)
            {
                m_SpellCooldownText = cooldownTextTr.GetComponentInChildren<TMP_Text>();
            }

            ability.cooldownText = m_SpellCooldownText;
            ability.slotMask = m_SpellSlotMask;
            ability.SetIcon(slotRoot);
            ability.state = Ability.AbilityState.ready;
        }
        // m_CooldownTime = ability.cooldownTime;
        
    }
    
    void Update()
    {
        foreach (var ability in m_abilities)
        {
            if (ability == null) continue;
            
            switch (ability.state)
            {
                case Ability.AbilityState.ready:
                    ability.cooldownText.text = "Ready";
                    if (ability.useAbilityAction.WasPressedThisFrame())
                    {
                        ability.Activate(gameObject);
                        ability.state = Ability.AbilityState.active;
                    }
                    break;
                case Ability.AbilityState.active:
                    if (m_ActiveDurationTime > 0)
                    {
                        m_ActiveDurationTime -= Time.deltaTime;
                    }
                    else
                    {
                        ability.Deactivate(gameObject);
                        ability.state = Ability.AbilityState.cooldown;
                        ability.currentCooldownTime = ability.cooldownTime;
                    }
                    break;
                case Ability.AbilityState.cooldown:
                    m_ActiveDurationTime = ability.activeTime;
                    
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
