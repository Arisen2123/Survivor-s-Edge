using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.UI;
using System.Collections;
using Unity.Netcode;

public class RatBossHealth : NetworkBehaviour, IDamageable
{
    public int expWorth;
    
    public float maxHealth = 50f;
    public float currentHealth;
    private AttackEffects effects;
    public Image HpBar;
    private SpriteRenderer SR;
    [Header("Multiplayer stats")]
    public NetworkVariable<float> NetHealth = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> NetMaxHealth = new(value: 50f, writePerm: NetworkVariableWritePermission.Server);
    private GameObject BossUIbar;
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        //if (expWorth <= 0) expWorth = gameObject.GetComponent<MageEnemyFSM>().expWorth;
        
        currentHealth = maxHealth;
        effects = GetComponent<AttackEffects>();
        SR = GetComponent<SpriteRenderer>();
        
        if (!IsNgoRunning) RefreshBar(currentHealth, maxHealth);
    }
    
    void Start()
    {
        GameObject uiHpBar = GameObject.FindWithTag("BossUI");
        if (uiHpBar != null)
        {
            HpBar = uiHpBar.GetComponent<Image>();
            BossUIbar = uiHpBar.transform.parent.gameObject;
        }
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
            
            StartCoroutine(DamageColor());

            if (NetHealth.Value <= 0)
            {
                Die();
                damageSource?.ServerAwardXp(expWorth);
            }
            return;
        }

        currentHealth = Mathf.Max(0f, currentHealth - attack.damage);
        RefreshBar(currentHealth, maxHealth);
        
        if (attack.effects != AttackStats.AttackEffectType.None)
        {
            effects.ApplyEffect(attack.effects, damageSource);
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
        //anim.SetBool("CanAttack", false);
    }

    public void BossDisable()
    {
        Destroy(gameObject);
        BossUIbar.SetActive(false);
    }
    
    public void ActivePortal()
    {
        GameObject portal = GameObject.FindWithTag("NextLevelPortal");
        portal.GetComponent<NextLevel>().NextLevelActivePortal();
    }

    private void OnHealthChanged(float oldV, float newV) => RefreshBar(newV, NetMaxHealth.Value);
    private void OnMaxHealthChanged(float oldV, float newV) => RefreshBar(NetHealth.Value, newV);
}
