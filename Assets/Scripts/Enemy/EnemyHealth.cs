using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
public class EnemyHealth : MonoBehaviour, IDamageable
{
    public int maxHealth = 100;
    public int currentHealth;
    private AttackEffects effects;

    private void Awake()
    {
        currentHealth = maxHealth;
        effects = GetComponent<AttackEffects>();
    }

    public void TakeHit(AttackStats.AttackData attack)
    {
        currentHealth -= attack.damage;
        Debug.Log($"{gameObject.name} otrzymał {attack.damage} dmg. HP: {currentHealth}");
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects);
        }
        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
