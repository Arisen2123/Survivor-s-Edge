using System.Linq;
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
    public int assignedSlot;
    public float currentCooldownTime;
    public InputAction useAbilityAction;

    private Image m_SpellIcon;
    
    public enum AbilityState
    {
        ready,
        cooldown,
        active
    }
    public AbilityState state;

    public virtual void Activate(GameObject parent) {}

    public void SetIcon(Transform slotRoot)
    {
        if (icon == null) return;
        
        m_SpellIcon = slotRoot ? slotRoot.GetComponentsInChildren<Image>(true)
                .FirstOrDefault(i => i.name == "Spell Icon")
            : null;
        m_SpellIcon.sprite = icon;
        m_SpellIcon.gameObject.SetActive(true);
    }
}
