using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbilityHolder : MonoBehaviour
{
    [Header("Shared")]
    public InputActionAsset inputActions;

    [Header("Singleplayer")]
    public HUDAbilities m_abilities;
    
    [Header("Multiplayer")]
    public AbilityDatabase abilityDb;
    [SerializeField] public PlayerNetAbilities netAbilities;
    [SerializeField] private PlayerNetStats netStats; 
    
    private Player m_Player;
    private Transform m_HUDRoot;

    private const int SlotCount = 6;
    
    private InputAction[] slotActions;

    private struct SlotUI
    {
        public Transform slotRoot;
        public Image icon;
        public Image mask;
        public TMP_Text cooldownText;
    }
    
    private SlotUI[] slotUi = new SlotUI[SlotCount];

    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    

    void Awake()
    {
        slotActions = new InputAction[SlotCount];

        for (int i = 0; i < SlotCount; i++)
        {
            slotActions[i] = inputActions.FindAction($"Spell Slot {i + 1}", true);
            slotActions[i]?.Enable();
        }
        
        if (!IsNgoRunning && m_abilities != null)
        {
            int abilityCounter = 0;
            foreach (Ability ability in m_abilities.abilities)
            {
                abilityCounter++;
                if (ability == null) continue;

                ability.useAbilityAction = inputActions.FindAction($"Spell Slot {abilityCounter}");
                if (ability.useAbilityAction != null) ability.useAbilityAction.Enable();

                ability.currentCooldownTime = 0;
            }
        }
    }

    public void Start()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        if (!ngoRunning)
        {
            StartSingleplayer();
            return;
        }

        StartMultiplayer();
    }

    private void StartSingleplayer()
    {
        int abilityCounter = 0;

        m_Player = FindFirstObjectByType<Player>();
        if (m_Player == null || m_Player.ResourceLevel == null) return;

        m_HUDRoot = m_Player.ResourceLevel.transform;
        if (m_HUDRoot == null) return;

        foreach (var ability in m_abilities.abilities)
        {
            abilityCounter++;
            if (ability == null) continue;

            var slotRoot = m_HUDRoot.Find($"HUD Background/Spellslots/Spell Slot {abilityCounter}");
            if (slotRoot == null) continue;

            var abilitySlot = slotRoot.GetComponent<AbilitySlot>();
            if (abilitySlot != null) abilitySlot.newAbility = ability;

            var images = slotRoot.GetComponentsInChildren<Image>(true);
            var mask = images.FirstOrDefault(i => i.name == "SpellCooldownMask");
            var icon = images.FirstOrDefault(i => i.name == "Spell Icon");

            TMP_Text cooldownText = null;
            var cooldownTextTr = m_HUDRoot.Find($"HUD Background/Spellslots/Spell Slot {abilityCounter}/Spell Cooldown Slot/Spell Cooldown Text");
            if (cooldownTextTr != null) cooldownText = cooldownTextTr.GetComponentInChildren<TMP_Text>();

            if (icon != null)
            {
                icon.sprite = null;
                icon.gameObject.SetActive(false);
            }

            if (cooldownText != null) cooldownText.text = string.Empty;
            
            ability.cooldownText = cooldownText;
            ability.slotMask = mask;
            ability.SetIcon(icon);
            ability.state = Ability.AbilityState.ready;
        }
    }

    private void StartMultiplayer()
    {
        if (netAbilities == null && NetworkManager.Singleton != null && NetworkManager.Singleton.LocalClient != null)
        {
            var po = NetworkManager.Singleton.LocalClient.PlayerObject;
            if (po != null) netAbilities = po.GetComponent<PlayerNetAbilities>();
        }

        if (netStats == null && NetworkManager.Singleton != null && NetworkManager.Singleton.LocalClient != null)
        {
            var po = NetworkManager.Singleton.LocalClient.PlayerObject;
            if (po != null) netStats = po.GetComponent<PlayerNetStats>();
        }

        m_HUDRoot = transform;

        CacheHUDSlots();

        RefreshAllSlots();
    }

    private void CacheHUDSlots()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            int slotNumber = i + 1;
            var slotRoot = m_HUDRoot.Find($"HUD Background/Spellslots/Spell Slot {slotNumber}");
            if (slotRoot == null)
                continue;

            var images = slotRoot.GetComponentsInChildren<Image>(true);
            var mask = images.FirstOrDefault(img => img.name == "SpellCooldownMask");
            var icon = images.FirstOrDefault(img => img.name == "Spell Icon");

            TMP_Text cooldownText = null;
            var cooldownTextTr = m_HUDRoot.Find($"HUD Background/Spellslots/Spell Slot {slotNumber}/Spell Cooldown Slot/Spell Cooldown Text");
            if (cooldownTextTr != null) cooldownText = cooldownTextTr.GetComponentInChildren<TMP_Text>();

            slotUi[i] = new SlotUI
            {
                slotRoot = slotRoot,
                icon = icon,
                mask = mask,
                cooldownText = cooldownText
            };
        }
    }
    
    
    
     private void Update()
    {
        if (!IsNgoRunning)
        {
            UpdateSingleplayer();
            return;
        }

        UpdateMultiplayer();
    }

    private void UpdateSingleplayer()
    {
        foreach (var ability in m_abilities.abilities)
        {
            if (ability == null) continue;

            switch (ability.state)
            {
                case Ability.AbilityState.ready:
                    if (ability.cooldownText == null || ability.slotMask == null) continue;
                    ability.cooldownText.text = "Ready";

                    if (ability.useAbilityAction != null && ability.useAbilityAction.WasPressedThisFrame())
                    {
                        if (m_Player.playerMana.value < ability.manaCost) return;
                        
                        if (!ability.CanActivate(gameObject)) return;
                        
                        m_Player.playerMana.value -= ability.manaCost;
                        ability.state = Ability.AbilityState.active;
                        ability.remainingActiveTime = ability.activeTime;
                        ability.Activate(gameObject);
                        
                    }
                    break;

                case Ability.AbilityState.active:
                    if (ability.remainingActiveTime > 0) ability.remainingActiveTime -= Time.deltaTime;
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
                        var remainingTime = (int)(ability.currentCooldownTime + 1);
                        if (ability.cooldownText != null) ability.cooldownText.text = $"{remainingTime}s";
                    }
                    else ability.state = Ability.AbilityState.ready;

                    if (ability.currentCooldownTime > 0 && ability.slotMask != null)
                        ability.slotMask.fillAmount = ability.currentCooldownTime / ability.cooldownTime;
                    break;
            }
        }
    }

    private void UpdateMultiplayer()
    {
        if (netAbilities == null || abilityDb == null) return;

        for (int i = 0; i < SlotCount; i++)
        {
            if (slotActions[i] != null && slotActions[i].WasPressedThisFrame())
            {
                netAbilities.RequestCast(i);
            }
        }

        RefreshAllSlots();
    }
    
    private void RefreshAllSlots()
    {
        for (int i = 0; i < SlotCount; i++)
            RefreshSlot(i);
    }

    private void RefreshSlot(int slotIndex)
    {
        var ui = slotUi[slotIndex];
        if (ui.slotRoot == null) return;

        int abilityId = netAbilities.GetSlot(slotIndex); // 0 = empty
        var ability = abilityId == 0 ? null : abilityDb.GetAbility(abilityId);

        // Icon
        if (ui.icon != null)
        {
            ui.icon.sprite = ability != null ? ability.icon : null;
            ui.icon.gameObject.SetActive(ability != null && ability.icon != null);
        }

        // Cooldown visuals
        float remaining = netAbilities.GetCooldown(slotIndex);
        float total = ability != null ? Mathf.Max(0.0001f, ability.cooldownTime) : 1f;

        if (ui.mask != null)
            ui.mask.fillAmount = (ability != null && remaining > 0f) ? Mathf.Clamp01(remaining / total) : 0f;

        if (ui.cooldownText != null)
        {
            if (ability == null) ui.cooldownText.text = "";
            else ui.cooldownText.text = remaining > 0f ? $"{Mathf.CeilToInt(remaining)}s" : "Ready";
        }
    }

    // Optional: called by your MultiplayerHUDSpawner right after Instantiate(hudNetPrefab)
    public void TryBindLocalPlayer()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening) return;

        var localClient = NetworkManager.Singleton.LocalClient;
        if (localClient == null || localClient.PlayerObject == null)
        {
            Invoke(nameof(TryBindLocalPlayer), 0f);
            return;
        }
        
        StartMultiplayer();
    }
    
}
