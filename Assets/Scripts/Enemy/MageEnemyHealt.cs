using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;

public class MageEnemyHealt : MonoBehaviour, IDamageable
{
    public float maxHealth = 50f;
    public float currentHealth;
    private AttackEffects effects;
    public Image HpBar;

    private void Awake()
    {
        currentHealth = maxHealth;
        HpBar.fillAmount = currentHealth/maxHealth;
        effects = GetComponent<AttackEffects>();
    }

    public void TakeHit(AttackStats.AttackData attack)
    {
        currentHealth -= attack.damage;
        HpBar.fillAmount = currentHealth / maxHealth;
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects);
        }
        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        GetComponent<MageEnemyFSM>().enabled = false;
        GetComponent<Animator>().SetTrigger("isDead");
    }
}
