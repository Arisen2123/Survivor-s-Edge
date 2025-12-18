using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;
public class EnemyHealth : MonoBehaviour, IDamageable
{
    public float maxHealth = 100f;
    public float currentHealth;
    private AttackEffects effects;
    private MeleeEnemyFSM fsm;
    public Image HpBar;

    private void Awake()
    {
        currentHealth = maxHealth;
        HpBar.fillAmount = currentHealth/maxHealth;
        effects = GetComponent<AttackEffects>();
        fsm = GetComponent<MeleeEnemyFSM>();
    }

    public void TakeHit(AttackStats.AttackData attack)
    {
        if (fsm != null && fsm.currentState == MeleeEnemyFSM.EnemyState.Patrol)
        {
            fsm.agent.ResetPath();
            fsm.currentState = MeleeEnemyFSM.EnemyState.ChasePlayer;
        }

        currentHealth -= attack.damage;
        HpBar.fillAmount = currentHealth / maxHealth;
        //Debug.Log(currentHealth / maxHealth);
        //Debug.Log($"{gameObject.name} otrzymał {attack.damage} dmg. HP: {currentHealth}");
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects);
        }
        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        GetComponent<MeleeEnemyFSM>().enabled = false;
        GetComponent<Animator>().SetTrigger("isDead");
    }
}
