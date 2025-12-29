using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;
using System.Collections;

public class MageEnemyHealt : MonoBehaviour, IDamageable
{
    public float maxHealth = 50f;
    public float currentHealth;
    private AttackEffects effects;
    public Image HpBar;
    private SpriteRenderer SR;

    private void Awake()
    {
        currentHealth = maxHealth;
        HpBar.fillAmount = currentHealth/maxHealth;
        effects = GetComponent<AttackEffects>();
        SR = GetComponent<SpriteRenderer>();
    }

    public void TakeHit(AttackStats.AttackData attack)
    {
        currentHealth -= attack.damage;
        HpBar.fillAmount = currentHealth / maxHealth;
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects);
        }
        StartCoroutine(DamageColor());
        if (currentHealth <= 0)
            Die();
    }

    private IEnumerator DamageColor()
    {
        SR.color = new Color32(255, 100, 100, 255);
        yield return new WaitForSeconds(0.5f);
        SR.color = Color.white;
    }
    private void Die()
    {
        GetComponent<MageEnemyFSM>().enabled = false;
        GetComponent<Animator>().SetTrigger("isDead");
    }
}
