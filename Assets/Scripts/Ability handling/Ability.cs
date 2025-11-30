using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Ability : ScriptableObject
{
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
    public BaseStatistic stats;
    
    
    public enum AbilityState
    {
        ready,
        cooldown,
        active
    }
    public AbilityState state;

    public virtual void Activate(GameObject parent) {}
    
    public virtual void Deactivate(GameObject parent) {}

    public void SetIcon(Image slotRoot, string componentName = "Spell Icon")
    {
        if (icon == null) return;
        
        // m_SpellIcon = slotRoot ? slotRoot.GetComponentsInChildren<Image>(true)
        //         .FirstOrDefault(i => i.name == componentName)
        //     : null;
        // m_SpellIcon.sprite = null;
        // m_SpellIcon.sprite = icon;
        slotRoot.sprite = icon;
        slotRoot.gameObject.SetActive(true);
    }
}
