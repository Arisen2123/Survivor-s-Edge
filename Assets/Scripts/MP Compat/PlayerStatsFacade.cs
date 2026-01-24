using Unity.Netcode;
using UnityEngine;

public sealed class PlayerStatsFacade : MonoBehaviour
{
    private Player spPlayer;
    private PlayerHealthSystem spHealthSystem;
    public PlayerNetStats netStats;
    private NetworkObject netObj;
    
    public BaseStatistic spStats;

    private void Awake()
    {
        spPlayer = GetComponent<Player>();
        spHealthSystem = GetComponent<PlayerHealthSystem>();
        netObj = GetComponent<NetworkObject>();
        netStats = GetComponent<PlayerNetStats>();
    }

    public bool IsMultiplayer =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening && netObj != null && netObj.IsSpawned;

    public void Heal(float amount)
    {
        if (IsMultiplayer)
        {
            if (NetworkManager.Singleton.IsServer) netStats.ServerHeal(amount);
            return;
        }
        
        spPlayer.AddHealth(amount);
    }

    public void ApplyShield(int amount)
    {
        if (IsMultiplayer)
        {
            netStats.ServerApplyShield(amount);
            return;
        }
        
        spHealthSystem.shieldHealth = amount;
    }

    public void AddMana(float amount)
    {
        if (IsMultiplayer)
        {
            if (NetworkManager.Singleton.IsServer) netStats.ServerAddMana(amount);
            return;
        }
        
        spPlayer.addMana((int)amount);
    }
}
