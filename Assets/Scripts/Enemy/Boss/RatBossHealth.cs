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
    public GameSummary SinglePlayerGameSummary;
    
    [Header("Multiplayer stats")]
    public NetworkVariable<float> NetHealth = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> NetMaxHealth = new(value: 50f, writePerm: NetworkVariableWritePermission.Server);
    
    private GameObject BossUIbar;
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private NetworkVariable<bool> IsBossAlive = new(
        true,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private void Awake()
    {
        GameObject uiHpBar = GameObject.FindWithTag("BossUI");
        if (uiHpBar != null)
        {
            HpBar = uiHpBar.GetComponent<Image>();
            BossUIbar = uiHpBar.transform.parent.gameObject;
        }
        //if (expWorth <= 0) expWorth = gameObject.GetComponent<MageEnemyFSM>().expWorth;
        
        currentHealth = maxHealth;
        effects = GetComponent<AttackEffects>();
        SR = GetComponent<SpriteRenderer>();
        
        if (!IsNgoRunning) RefreshBar(currentHealth, maxHealth);
    }
    
    
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetMaxHealth.Value *= NetworkManager.Singleton.ConnectedClients.Count; 
            NetHealth.Value = NetMaxHealth.Value;
        }

        NetHealth.OnValueChanged += OnHealthChanged;
        NetMaxHealth.OnValueChanged += OnMaxHealthChanged;

        IsBossAlive.OnValueChanged += OnStatusChanged;

        RefreshBar(NetHealth.Value, NetMaxHealth.Value);
    }

    public override void OnNetworkDespawn()
    {
        NetHealth.OnValueChanged -= OnHealthChanged;
        NetMaxHealth.OnValueChanged -= OnMaxHealthChanged;
        
        IsBossAlive.OnValueChanged -= OnStatusChanged;
    }
    
    private void OnStatusChanged(bool oldV, bool newV)
    {
        BossUIbar.SetActive(newV);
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
        Animator anim = GetComponent<Animator>();
           
        anim.SetTrigger("isDead");
        //anim.SetBool("CanAttack", false);
        if (IsServer) IsBossAlive.Value = false;
    }

    public void BossDisable()
    {
        DespawnOrDestroy();
        if (IsServer) DisableBossHPBarClientRpc();
    }
    
    public void ActivePortal()
    {
        if (!IsNgoRunning)
        {
            GameObject portal = GameObject.FindWithTag("NextLevelPortal");
            portal.GetComponent<NextLevel>().NextLevelActivePortal();
        }
        else
        {
            GameObject portal = GameObject.FindWithTag("NextLevelPortal");
            portal.GetComponent<PortalHandlerMultiplayer>().ActivatePortal();
        }
    }
    
    private void DespawnOrDestroy()
    {
        if (IsNgoRunning)
        {
            gameObject.GetComponent<NetDispawnOnHit>().Despawn();
        }
        else
        {
            Destroy(gameObject);
            BossUIbar.SetActive(false);
        }
    }

    [ClientRpc]
    private void DisableBossHPBarClientRpc()
    {
        BossUIbar.SetActive(false);
    }

    private void OnHealthChanged(float oldV, float newV) => RefreshBar(newV, NetMaxHealth.Value);
    private void OnMaxHealthChanged(float oldV, float newV) => RefreshBar(NetHealth.Value, newV);
}
