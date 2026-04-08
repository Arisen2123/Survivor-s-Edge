using Unity.Netcode;
using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;

public class BalistaHealth : NetworkBehaviour, IDamageable
{
    public float maxHealth = 100f;
    public float currentHealth;
    private AttackEffects effects;
    public Image HpBar;
    
    [Header("Multiplayer stats")]
    public NetworkVariable<float> NetHealth = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> NetMaxHealth = new(value: 100f, writePerm: NetworkVariableWritePermission.Server);
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        currentHealth = maxHealth;
        HpBar.fillAmount = currentHealth/maxHealth;
        effects = GetComponent<AttackEffects>();
    }
    
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetHealth.Value = NetMaxHealth.Value;
        }

        NetHealth.OnValueChanged += OnHealthChanged;
        NetMaxHealth.OnValueChanged += OnMaxHealthChanged;

        RefreshBar(NetHealth.Value, NetMaxHealth.Value);
    }

    public override void OnNetworkDespawn()
    {
        NetHealth.OnValueChanged -= OnHealthChanged;
        NetMaxHealth.OnValueChanged -= OnMaxHealthChanged;
    }

    public void TakeHit(AttackStats.AttackData attack, ProjectileDamageSource damageSource)
    {
        if (IsNgoRunning)
        {
            if (!IsServer) return;
            
            NetHealth.Value = Mathf.Max(0f, NetHealth.Value - attack.damage);
            
            if (attack.effects != AttackStats.AttackEffectType.None)
                effects.ApplyEffect(attack.effects, damageSource);

            if (NetHealth.Value <= 0)
            {
                Die();
            }
            return;
        }
        
        currentHealth = Mathf.Max(0f, currentHealth - attack.damage);
        RefreshBar(currentHealth, maxHealth);
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects, damageSource);
        }
        
        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        DespawnOrDestroy();
    }
    
    private void RefreshBar(float hp, float max)
    {
        if (HpBar != null)
        {
            HpBar.fillAmount = hp / max;
        }
    }
    
    private void DespawnOrDestroy()
    {
        if (IsNgoRunning) gameObject.GetComponent<NetDispawnOnHit>().Despawn();
        else
        {
            gameObject.SetActive(false);
        }
    }
    
    private void OnHealthChanged(float oldV, float newV) => RefreshBar(newV, NetMaxHealth.Value);
    private void OnMaxHealthChanged(float oldV, float newV) => RefreshBar(NetHealth.Value, newV);
}
