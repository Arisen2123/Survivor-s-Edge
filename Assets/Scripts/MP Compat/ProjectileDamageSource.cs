using Unity.Netcode;
using UnityEngine;

public sealed class ProjectileDamageSource : MonoBehaviour
{
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    public ulong AttackerClientId { get; private set; }
    public PlayerNetStats NetStats { get; private set; }
    public BaseStatistic SpStats { get; private set; }

    public void InitFromShooter(GameObject shooter)
    {
        if (!IsNgoRunning)
        {
            SpStats = shooter != null ? shooter.GetComponent<BaseStatsHandler>()?.stats : null;
            return;
        }
        
        var no = shooter != null ? shooter.GetComponent<NetworkObject>() : null;
        AttackerClientId = no != null ? no.OwnerClientId : 0;

        NetStats = shooter != null ? shooter.GetComponent<PlayerNetStats>() : null;
    }
    
    public void ServerAwardXp(int amount)
    {
        if (!IsNgoRunning || NetworkManager.Singleton == null) return;
        if (!NetworkManager.Singleton.IsServer) return;

        // Preferred: use cached NetStats if available
        if (NetStats != null)
        {
            NetStats.ServerAddXp(amount);
            return;
        }

        // Fallback: resolve player object from AttackerClientId
        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(AttackerClientId, out var client) &&
            client != null && client.PlayerObject != null)
        {
            var stats = client.PlayerObject.GetComponent<PlayerNetStats>();
            if (stats != null) stats.ServerAddXp(amount);
        }
    }

    public int GetDex()
    {
        if (IsNgoRunning) return NetStats != null ? NetStats.Agility.Value : 0;
        return SpStats != null ? SpStats.baseDex : 0;
    }

    public int GetInt()
    {
        if (IsNgoRunning) return NetStats != null ? NetStats.Intelligence.Value : 0;
        return SpStats != null ? SpStats.baseInt : 0;
    }

    public int GetCrit()
    {
        if (IsNgoRunning) return NetStats != null ? NetStats.CriticalChance.Value : 0;
        return SpStats != null ? SpStats.BaseCrit : 0;
    }
}
