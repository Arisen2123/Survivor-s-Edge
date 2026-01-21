using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;
using System.Collections;
using Unity.Netcode;

public class MageEnemyHealt : NetworkBehaviour, IDamageable
{
    public int expWorth;
    
    public float maxHealth = 50f;
    public float currentHealth;
    private AttackEffects effects;
    public Image HpBar;
    private SpriteRenderer SR;
    
    [Header("Multiplayer stats")]
    public NetworkVariable<float> Health = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> MaxHealth = new(value: 50f, writePerm: NetworkVariableWritePermission.Server);
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        currentHealth = maxHealth;
        effects = GetComponent<AttackEffects>();
        SR = GetComponent<SpriteRenderer>();
        
        if (!IsNgoRunning) RefreshBar(currentHealth, maxHealth);
    }
    
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            Health.Value = MaxHealth.Value;
        }

        Health.OnValueChanged += OnHealthChanged;
        MaxHealth.OnValueChanged += OnMaxHealthChanged;

        RefreshBar(Health.Value, MaxHealth.Value);
    }

    public override void OnNetworkDespawn()
    {
        Health.OnValueChanged -= OnHealthChanged;
        MaxHealth.OnValueChanged -= OnMaxHealthChanged;
    }

    public void TakeHit(AttackStats.AttackData attack, ProjectileDamageSource damageSource)
    {
        if (IsNgoRunning)
        {
            if (!IsServer) return;
            
            Health.Value = Mathf.Max(0f, Health.Value - attack.damage);
            
            StartCoroutine(DamageColor());

            if (Health.Value <= 0)
            {
                Die();
                Debug.Log(damageSource.AttackerClientId);
                damageSource?.ServerAwardXp(expWorth);
            }
            return;
        }

        currentHealth = Mathf.Max(0f, currentHealth - attack.damage);
        RefreshBar(currentHealth, maxHealth);
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects);
        }
        StartCoroutine(DamageColor());
        if (currentHealth <= 0)
        {
            Die();
            GameObject.Find("Player").GetComponent<Player>().addExperience(expWorth);
        }
    }

    private void RefreshBar(float hp, float max)
    {
        if (HpBar != null)
        {
            HpBar.fillAmount = hp / max;
        }
    }

    private IEnumerator DamageColor()
    {
        SR.color = new Color32(255, 100, 100, 255);
        yield return new WaitForSeconds(0.5f);
        SR.color = Color.white;
    }
    private void Die()
    {
        Animator anim = GetComponent<Animator>();
        
        anim.SetTrigger("isDead");
        anim.SetBool("CanAttack", false);
    }
    
    private void OnHealthChanged(float oldV, float newV) => RefreshBar(newV, MaxHealth.Value);
    private void OnMaxHealthChanged(float oldV, float newV) => RefreshBar(Health.Value, newV);
}
