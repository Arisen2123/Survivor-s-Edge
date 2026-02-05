using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Ability : ScriptableObject
{
    public int abilityId;
    public new string name;
    public Sprite icon;
    public string description;
    public float cooldownTime;
    public float activeTime;
    public float remainingActiveTime;
    public float manaCost;
    public int abilityPointCost;
    
    [HideInInspector] public float currentCooldownTime;
    [HideInInspector] public InputAction useAbilityAction;
    [HideInInspector] public Image slotMask;
    [HideInInspector] public TMP_Text cooldownText;

    private Image m_SpellIcon;
    public BaseStatistic spStats;
    
    
    public enum AbilityState
    {
        ready,
        cooldown,
        active
    }
    public AbilityState state;

    public virtual void Activate(GameObject parent) {}
    
    public virtual void Deactivate(GameObject parent) {}

    public virtual bool CanActivate(GameObject parent)
    {
        return true;
    }

    public void RefundMana(GameObject parent)
    {
        parent.GetComponent<Player>().playerMana.value += manaCost;
    }

    public void SetIcon(Image slotRoot, string componentName = "Spell Icon", bool clear = false)
    {
        if (icon == null) return;
        slotRoot.sprite = icon;
        slotRoot.gameObject.SetActive(true);
    }

    public bool IsMultiplayer()
    {
        return NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    }

}
