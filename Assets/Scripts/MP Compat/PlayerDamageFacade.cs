using Unity.Netcode;
using UnityEngine;

public sealed class PlayerDamageFacade : MonoBehaviour
{
    private PlayerHealthSystem spHealth;
    private PlayerNetStats netStats;
    private NetworkObject netObj;
    
    private bool IsMultiplayer =>
        NetworkManager.Singleton != null &&
        NetworkManager.Singleton.IsListening &&
        netObj != null &&
        netObj.IsSpawned;

    private void Awake()
    {
        spHealth = GetComponent<PlayerHealthSystem>();
        netStats = GetComponent<PlayerNetStats>();
        netObj = GetComponent<NetworkObject>();
    }

    public void ApplyHit(AttackStats.AttackData attack)
    {
        Debug.Log($"ApplyHit {attack.damage}");
        if (!IsMultiplayer)
        {
            if (spHealth != null) spHealth.TakeHit(attack);
            return;
        }

        if (!NetworkManager.Singleton.IsServer) return;
        
        if (netStats == null) return;
        
        netStats.ServerApplyDamage(attack.damage);
    }
}
