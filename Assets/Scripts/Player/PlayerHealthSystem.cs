using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;

public class PlayerHealthSystem : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerResource PlayerHealth;
    private AttackEffects effects;

    private void Awake()
    {
        effects = GetComponent<AttackEffects>();
    }

    public void TakeHit(AttackStats.AttackData attack)
    {
        PlayerHealth.value -= attack.damage;
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects);
        }
        if (PlayerHealth.value <= 0)
            Die();
    }

    private void Die()
    {
        //Debug.Log("smierc");
    }
}
