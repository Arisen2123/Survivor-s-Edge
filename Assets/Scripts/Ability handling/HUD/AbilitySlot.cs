using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbilitySlot : MonoBehaviour, IDropHandler
{
    [HideInInspector] public AbilityHolder abilityHolder;
    public Ability newAbility;
    public InputActionAsset actions;
    [HideInInspector] public int slotNumber;
    private Player player;

    void Awake()
    {
        
    }

    private void OnEnable()
    {
        var playerGO = GameObject.FindGameObjectWithTag("Hunter");
        if (playerGO == null)  playerGO = GameObject.FindGameObjectWithTag("Mage");
        
        player = playerGO.GetComponent<Player>();
        abilityHolder = playerGO.GetComponent<AbilityHolder>();
        slotNumber = int.Parse(gameObject.name.Split(" ")[2]);
    }

    void Update()
    {
        if (player == null)
        {
            var playerGO = GameObject.FindGameObjectWithTag("Hunter");
            if (playerGO == null)  playerGO = GameObject.FindGameObjectWithTag("Mage");
            player = playerGO.GetComponent<Player>();
            abilityHolder = playerGO.GetComponent<AbilityHolder>();
            slotNumber = int.Parse(gameObject.name.Split(" ")[2]);
        }
        
        foreach (Image image in GetComponentsInChildren<Image>(true))
        {
            if (image.gameObject.name == "NoManaMask")
            {
                if (abilityHolder.m_abilities.abilities[slotNumber - 1] == null) return;
                
                if (player.playerMana.value < abilityHolder.m_abilities.abilities[slotNumber - 1].manaCost)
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
    
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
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
    }
}
