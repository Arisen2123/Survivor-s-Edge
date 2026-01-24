using Unity.Netcode;
using UnityEngine;

public sealed class PlayerDamageFacade : MonoBehaviour
{
    private PlayerHealthSystem spHealth;
    private PlayerNetStats netStats;
    private NetworkObject netObj;
    private PlayerGetEffect effects;
    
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
        effects = GetComponent<PlayerGetEffect>();
    }

    public void ApplyHit(AttackStats.AttackData attack)
    {
        Debug.Log($"[PlayerDamageFacade] Hit! MP={IsMultiplayer}, Server={NetworkManager.Singleton?.IsServer}, effects={attack.effects}");
        
        if (!IsMultiplayer)
        {
            if (spHealth != null) spHealth.TakeHit(attack);
            return;
        }

        if (!NetworkManager.Singleton.IsServer) return;
        if (netStats == null) return;
        
        netStats.ServerApplyDamage(attack.damage);
        
        if (attack.effects != AttackStats.AttackEffectType.None && effects != null)
            effects.ApplyEffect(attack.effects);
    }
    
    // [ServerRpc]
    // private void ApplyHitServerRpc(int damage, int effect)
    // {
    //     if (netStats != null) netStats.ServerApplyDamage(damage);
    //
    //     var eff = (AttackStats.AttackEffectType)effect;
    //     if (eff != AttackStats.AttackEffectType.None && effects != null)
    //         effects.ServerStartEffect(eff); // see next patch
    // }
}
