using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNetStats : NetworkBehaviour
{
    [Header("HP bar")]
    [SerializeField] private Image healthBar;
    
    private const float BaseMaxHealth = 90f;
    private const float BaseMaxMana = 100f;
    private const float HealthPerVit = 10f;
    private const float ManaPerInt = 10f;
    
    [Header("HUD stats")]
    public NetworkVariable<float> Health = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> MaxHealth = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> Mana = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> MaxMana = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Experience = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> MaxExperience = new(writePerm: NetworkVariableWritePermission.Server);
    
    [Header("Other stats")]
    public NetworkVariable<int> Shield = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Level = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> AbilityPoints = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Strength = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Vitality = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Agility = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Intelligence = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> CriticalChance = new(writePerm: NetworkVariableWritePermission.Server);
    
    [Header("Game summary")]
    public NetworkVariable<int> CollectedXP = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> EnemiesKilled = new(writePerm: NetworkVariableWritePermission.Server);
    
    public NetworkVariable<bool> Initialized =
        new(writePerm: NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        Health.OnValueChanged += OnHealthChanged;
        MaxHealth.OnValueChanged += OnMaxHealthChanged;
        
        if (IsOwner) healthBar.canvas.gameObject.SetActive(false);
        
        if (!IsServer) return;
        
        if (Initialized.Value) return;
        Initialized.Value = true;
        
        MaxHealth.Value = BaseMaxHealth;
        MaxMana.Value = BaseMaxMana;
        
        ServerRecomputeDerivedMax();

        Health.Value = MaxHealth.Value;
        Mana.Value = MaxMana.Value;

        Level.Value = 1;
        MaxExperience.Value = 150;
        
        AbilityPoints.Value = 6;
        
        CollectedXP.Value = 0;
        EnemiesKilled.Value = 0;
        
        RefreshBar(Health.Value, MaxHealth.Value);
        
    }
    
    public void ServerRecomputeDerivedMax()
    {
        if (!IsServer) return;

        MaxHealth.Value = BaseMaxHealth + Vitality.Value * HealthPerVit;
        MaxMana.Value   = BaseMaxMana + Intelligence.Value * ManaPerInt;
        
        Health.Value = Mathf.Min(Health.Value, MaxHealth.Value);
        Mana.Value = Mathf.Min(Mana.Value, MaxMana.Value);
    }

    public void ServerApplyDamage(int amount)
    {
        if (!IsServer) return;

        if (Shield.Value - amount >= 0)
        {
            Shield.Value -= amount;
        }
        else
        {
            Shield.Value = 0;
            Health.Value = Mathf.Max(0, Health.Value + (Shield.Value - amount));
        }
    }

    public void ServerApplyShield(int amount)
    {
        if (!IsServer) return;
        Shield.Value = amount;
    }

    public void ServerHeal(float amount)
    {
        if (!IsServer) return;
        Health.Value = Mathf.Min(MaxHealth.Value, Health.Value + amount);
    }

    public bool ServerTrySpendMana(int cost)
    {
        if (!IsServer) return false;
        if (Mana.Value < cost) return false;
        Mana.Value -= cost;
        return true;
    }
    
    public void ServerAddMana(float amount)
    {
        if (!IsServer) return;
        Mana.Value = Mathf.Min(MaxMana.Value, Mana.Value + amount);
    }

    public void ServerAddXp(int amount)
    {
        if (!IsServer) return;
        
        Experience.Value += amount;

        while (Experience.Value >= MaxExperience.Value)
        {
            Experience.Value -= MaxExperience.Value;
            Level.Value += 1;
            AbilityPoints.Value += 1;
            MaxExperience.Value = Mathf.RoundToInt(MaxExperience.Value * 1.3f);
        }
    }
    
    private void RefreshBar(float hp, float max)
    {
        if (healthBar != null)
        {
            healthBar.fillAmount = hp / max;
        }
    }
    
    private void OnHealthChanged(float oldV, float newV)
    {
        RefreshBar(newV, MaxHealth.Value);
        
        if (!IsServer) return;

        // Trigger once, when crossing to 0
        if (oldV > 0f && newV <= 0f)
        {
            var respawn = GetComponent<NetworkPlayerRespawn>();
            if (respawn != null)
                respawn.ServerOnDied();
        }
    }

    public void ResetSessionStats()
    {
        if (!IsServer) return;
        EnemiesKilled.Value = 0;
        CollectedXP.Value = 0;
    }
    private void OnMaxHealthChanged(float oldV, float newV) => RefreshBar(Health.Value, newV);
}
