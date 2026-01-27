using UnityEngine;
using UnityEngine.SceneManagement;
using IDamageable = InterfaceDamageable.IDamageable;

public class PlayerHealthSystem : MonoBehaviour, IDamageable
{
    public int shieldHealth = 0;
    
    [SerializeField] private PlayerResource PlayerHealth;
    [SerializeField] private PlayerResource PlayerMana;
    private PlayerGetEffect effects;

    [SerializeField] private GameObject EndRunUI;

    private void Awake()
    {
        effects = GetComponent<PlayerGetEffect>();
    }

    public void TakeHit(AttackStats.AttackData attack, ProjectileDamageSource damageSource = null)
    {
        if (shieldHealth - attack.damage > 0)
        {
            shieldHealth -= attack.damage;
        }
        else if (shieldHealth > 0)
        {
            PlayerHealth.value -= attack.damage - shieldHealth;
            GameObject.Find("Barrier(Clone)").GetComponent<Animator>().SetTrigger("collapse");
        }
        else
        {
            PlayerHealth.value -= attack.damage;
        
            if (attack.effects != AttackStats.AttackEffectType.None)
            {
                effects.ApplyEffect(attack.effects);
            }
            if (PlayerHealth.value <= 0)
                Die();
        }
    }

    private void Die()
    {
        GetComponent<Animator>().SetTrigger("isDead");
    }

    private void ResetAfterDeath()
    {
        //PlayerHealth.value = PlayerHealth.baseMaxValue;
        //PlayerMana.value = PlayerMana.baseMaxValue;
        //SceneManager.LoadScene("StartingLocation");
        this.gameObject.SetActive(false);
        EndRunUI.gameObject.GetComponent<EndRunUI>().isDefeat = true;
        EndRunUI.SetActive(true);
    }
}
