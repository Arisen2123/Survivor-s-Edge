using Unity.Netcode;
using UnityEngine;

public class PlayerNetStats : NetworkBehaviour
{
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
    
    public NetworkVariable<bool> Initialized =
        new(writePerm: NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        
        if (Initialized.Value) return;
        Initialized.Value = true;
        
        MaxHealth.Value = 100 + (int)(Vitality.Value * 0.1f);
        MaxMana.Value = 100 + (int)(Intelligence.Value * 0.1f);

        Health.Value = MaxHealth.Value;
        Mana.Value = MaxMana.Value;

        Level.Value = 1;
        MaxExperience.Value = 100;
    }

    public void ServerApplyDamage(int amount)
    {
        if (!IsServer) return;

        if (Shield.Value - amount > 0)
        {
            Shield.Value -= amount;
        }
        else
        {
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
            MaxExperience.Value = Mathf.RoundToInt(MaxExperience.Value * 1.2f);
        }
    }
}
