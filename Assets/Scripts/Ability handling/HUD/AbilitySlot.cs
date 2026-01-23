using System;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbilitySlot : MonoBehaviour, IDropHandler
{
    [HideInInspector] public AbilityHolder abilityHolder;
    [HideInInspector] public int slotNumber;
    
    private Player playerSp;
    private PlayerNetStats netStats;
    private PlayerNetAbilities netAbilities;
    
    public Ability newAbility;
    public InputActionAsset actions;
    
    private Image noManaMask;

    private GameObject playerGO;
    
    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    void Awake()
    {
        slotNumber = int.Parse(gameObject.name.Split(' ')[2]);

        foreach (var img in GetComponentsInChildren<Image>(true))
        {
            if (img.gameObject.name == "NoManaMask")
            {
                noManaMask = img;
                break;
            }
        }
    }

    private void OnEnable()
    {
        playerGO = GameObject.FindGameObjectWithTag("Hunter");
        if (playerGO == null)  playerGO = GameObject.FindGameObjectWithTag("Mage");
        
        
        if (IsNgoRunning)
        {
            netStats = playerGO.GetComponent<PlayerNetStats>();
            abilityHolder = GetComponentInParent<AbilityHolder>();
            slotNumber = int.Parse(gameObject.name.Split(" ")[2]);
        }
        else
        {
            playerSp = playerGO.GetComponent<Player>();
            abilityHolder = playerGO.GetComponent<AbilityHolder>();
            slotNumber = int.Parse(gameObject.name.Split(" ")[2]);
        }
    }

    void Update()
    {
        if (IsNgoRunning)
        {
            if (abilityHolder == null || abilityHolder.abilityDb == null)
            {
                noManaMask.gameObject.SetActive(false);
                return;
            }
            
            var po = NetworkManager.Singleton.LocalClient?.PlayerObject;
            if (po == null)
            {
                noManaMask.gameObject.SetActive(false);
                return;
            }
            
           netStats = playerGO.GetComponent<PlayerNetStats>();
           netAbilities = playerGO.GetComponent<PlayerNetAbilities>();

           if (netAbilities == null || netStats == null)
           {
               noManaMask.gameObject.SetActive(false);
               return;
           }

           int slotIndex = slotNumber - 1;
           int abilityId = netAbilities.GetSlot(slotIndex);

           if (abilityId == 0)
           {
               noManaMask.gameObject.SetActive(false);
               return;
           }
           
           var ability = abilityHolder.abilityDb.GetAbility(abilityId);
           if (ability == null)
           {
               noManaMask.gameObject.SetActive(false);
               return;
           }

           noManaMask.gameObject.SetActive(netStats.Mana.Value < Mathf.RoundToInt(ability.manaCost));
        }
        
        else
        {
            if (playerSp == null)
            {
                playerSp = playerGO.GetComponent<Player>();
                abilityHolder = playerGO.GetComponent<AbilityHolder>();
                slotNumber = int.Parse(gameObject.name.Split(" ")[2]);
            }
            
            foreach (Image image in GetComponentsInChildren<Image>(true))
            {
                if (image.gameObject.name == "NoManaMask")
                {
                    if (abilityHolder.m_abilities.abilities[slotNumber - 1] == null) return;
                
                    if (playerSp.playerMana.value < abilityHolder.m_abilities.abilities[slotNumber - 1].manaCost)
                    {
                        image.gameObject.SetActive(true);
                    }
                    else
                    {
                        image.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
    
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            bool ngoRunning = IsNgoRunning;
            if (!ngoRunning)
            {
                newAbility = eventData.pointerDrag.GetComponent<DragNDrop>().ability;
                newAbility.state = Ability.AbilityState.active;
                for (int i = 1; i <= 6; i++)
                {
                    if (i == slotNumber)
                    {
                        if (!abilityHolder.m_abilities.abilities.Contains(newAbility))
                        {
                            newAbility.useAbilityAction = actions.FindAction($"Spell Slot {i}");
                            if (newAbility.useAbilityAction != null) newAbility.useAbilityAction.Enable();
                            newAbility.currentCooldownTime = 0;
                            abilityHolder.m_abilities.abilities[i-1] = newAbility;
                        }
                        abilityHolder.Start();
                        gameObject.GetComponent<ShowTooltip>().RefreshReferences();
                        break;
                    }
                }
            }
            else
            {
                var drag = eventData.pointerDrag.GetComponent<DragNDrop>();
                if (drag == null) return;
                
                int abilityId = drag.abilityId;
                if (abilityId == 0) return;

                var po = NetworkManager.Singleton.LocalClient?.PlayerObject;
                netAbilities = po != null ? po.GetComponent<PlayerNetAbilities>() : null;
                if (netAbilities == null) return;
                
                Debug.Log("Ability ID: " + abilityId);

                for (int i = 0; i < PlayerNetAbilities.SlotCount; i++)
                {
                    if (i == slotNumber -1) continue;
                    if (netAbilities.GetSlot(i) == abilityId) return;
                }
                
                netAbilities.RequestEquip(slotNumber - 1, abilityId);
            }
            
            
        }
    }
}
