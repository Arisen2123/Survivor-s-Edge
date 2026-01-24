using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;

public class BalistaHealth : MonoBehaviour, IDamageable
{
    public float maxHealth = 100f;
    public float currentHealth;
    private AttackEffects effects;
    public Image HpBar;

    private void Awake()
    {
        currentHealth = maxHealth;
        HpBar.fillAmount = currentHealth/maxHealth;
        effects = GetComponent<AttackEffects>();
    }

    public void TakeHit(AttackStats.AttackData attack, ProjectileDamageSource damageSource)
    {
        currentHealth -= attack.damage;
        HpBar.fillAmount = currentHealth / maxHealth;
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects, damageSource);
        }
        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }
}
