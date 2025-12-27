using Unity.Netcode;
using UnityEngine;

public class PlayerNetStats : NetworkBehaviour
{
    public NetworkVariable<int> Health = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> MaxHealth = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Mana = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> MaxMana = new(writePerm: NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        // Set defaults (replace with your stat calc).
        if (MaxHealth.Value <= 0) MaxHealth.Value = 100;
        if (MaxMana.Value <= 0) MaxMana.Value = 100;

        if (Health.Value <= 0) Health.Value = MaxHealth.Value;
        if (Mana.Value <= 0) Mana.Value = MaxMana.Value;
    }

    public void ServerApplyDamage(int amount)
    {
        if (!IsServer) return;
        Health.Value = Mathf.Max(0, Health.Value - amount);
    }

    public void ServerHeal(int amount)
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
}
