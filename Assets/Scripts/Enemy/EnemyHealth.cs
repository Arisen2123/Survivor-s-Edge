using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;
using System.Collections;
using NUnit.Framework;
using Unity.Netcode;

public class EnemyHealth : NetworkBehaviour, IDamageable
{
    public int expWorth;
    
    public float maxHealth = 100f;
    public float currentHealth;
    private AttackEffects effects;
    private MeleeEnemyFSM fsm;
    public Image HpBar;
    private SpriteRenderer SR;
    public GameSummary SinglePlayerGameSummary;
    [Header("Multiplayer stats")]
    public NetworkVariable<float> NetHealth = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> NetMaxHealth = new(value: 50f, writePerm: NetworkVariableWritePermission.Server);
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        if (expWorth <= 0) expWorth = gameObject.GetComponent<MeleeEnemyFSM>().expWorth;
        
        currentHealth = maxHealth;
        HpBar.fillAmount = currentHealth/maxHealth;
        effects = GetComponent<AttackEffects>();
        fsm = GetComponent<MeleeEnemyFSM>();
        SR = GetComponent<SpriteRenderer>();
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
            
            if (fsm != null && fsm.currentState == MeleeEnemyFSM.EnemyState.Patrol)
            {
                fsm.agent.ResetPath();
                fsm.currentState = MeleeEnemyFSM.EnemyState.ChasePlayer;
            }
            
            NetHealth.Value = Mathf.Max(0f, NetHealth.Value - attack.damage);
            
            if (attack.effects != AttackStats.AttackEffectType.None)
                effects.ApplyEffect(attack.effects, damageSource);
            
            StartCoroutine(DamageColor());

            if (NetHealth.Value <= 0)
            {
                Die();
                damageSource?.ServerAwardXp(expWorth);
                
                if (damageSource != null)
                {
                    damageSource.NetStats.CollectedXP.Value += expWorth;
                    damageSource.NetStats.EnemiesKilled.Value++;
                }
                else
                {
                    Debug.Log("No player object found to set summary");
                }
                
            }
            return;
        }
        
        if (fsm != null && fsm.currentState == MeleeEnemyFSM.EnemyState.Patrol)
        {
            fsm.agent.ResetPath();
            fsm.currentState = MeleeEnemyFSM.EnemyState.ChasePlayer;
        }

        currentHealth -= attack.damage;
        HpBar.fillAmount = currentHealth / maxHealth;
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects, damageSource);
        }

        StartCoroutine(DamageColor());
        if (currentHealth <= 0)
        {
            Die();
            GameObject.Find("Player").GetComponent<Player>().addExperience(expWorth);
            SinglePlayerGameSummary.CollectedExp += expWorth;
            SinglePlayerGameSummary.defeatedEnemies += 1;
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
        // GetComponent<MeleeEnemyFSM>().enabled = false;
        fsm.currentState = MeleeEnemyFSM.EnemyState.isDefeat;
        GetComponent<Animator>().SetBool("isDefeat", true);
        GetComponent<Animator>().SetTrigger("isDead");
    }
    
    private void OnHealthChanged(float oldV, float newV) => RefreshBar(newV, NetMaxHealth.Value);
    private void OnMaxHealthChanged(float oldV, float newV) => RefreshBar(NetHealth.Value, newV);
}
