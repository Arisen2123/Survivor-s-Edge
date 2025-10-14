using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SpellHeal : MonoBehaviour
{
    public InputActionAsset actions;
    public int spellSlot;
    public int healAmount;
    
    [SerializeField] private Cooldown cooldown;
    
    private InputAction m_SpellAction;
    private Player m_Player;
    private Transform m_HUDRoot;
    private Image m_SpellSlotMask;
    private TMP_Text m_SpellCooldownText;
    
    private void Awake()
    {
        m_SpellAction = actions.FindAction($"Spell Slot {spellSlot}");
        if (m_SpellAction != null) m_SpellAction.Enable();
    }

    private void Start()
    {
        m_Player = FindFirstObjectByType<Player>();
        if (m_Player == null || m_Player.ResourceLevel == null) return;
        
        m_HUDRoot = m_Player.ResourceLevel.transform;
        if (m_HUDRoot == null) return;
        
        var slotRoot = m_HUDRoot.Find($"HUD Background/Spellslots/Spell Slot ({spellSlot})");
        
        m_SpellSlotMask = slotRoot ? slotRoot.GetComponentsInChildren<Image>(true)
                .FirstOrDefault(i => i.name == "SpellCooldownMask")
            : null;
        
        var cooldownTextPath = $"HUD Background/Spellslots/Spell Slot ({spellSlot})/Spell Cooldown Slot/Spell Cooldown Text";
        var cooldownTextTr = m_HUDRoot.Find(cooldownTextPath);
        if (cooldownTextTr != null)
        {
            m_SpellCooldownText = cooldownTextTr.GetComponentInChildren<TMP_Text>();
        }
    }

    private void Update()
    {
        if (m_SpellAction == null || m_Player == null) return;
        
        if (m_SpellAction.WasPressedThisFrame())
        {
            if (cooldown.isOnCooldown) return;
            m_Player.addHealth(healAmount);
            cooldown.StartCooldown();
        }

        if (m_SpellSlotMask != null)
        {
            m_SpellSlotMask.fillAmount = cooldown.RemainingCooldown()/cooldown.cooldownTime;
        }

        if (m_SpellCooldownText != null)
        {
            if (cooldown.RemainingCooldown() == 0)
            {
                m_SpellCooldownText.text = "Ready";
            }
            else
            {
                var remainingTime = (int)cooldown.RemainingCooldown()+1;
                m_SpellCooldownText.text = remainingTime.ToString() + "s";
            }
            
        }
    }
}
