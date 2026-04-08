using Unity.Netcode;
using UnityEngine;

public sealed class PlayerDamageFacade : MonoBehaviour
{
    private PlayerHealthSystem spHealth;
    private PlayerNetStats netStats;
    [SerializeField] private BaseStatistic spStats;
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
        var modAttack = attack;
        if (!IsMultiplayer)
        {
            if (spStats != null) modAttack.damage -= (modAttack.damage * spStats.baseStr)/10;
            if (spHealth != null) spHealth.TakeHit(modAttack);
            return;
        }

        if (!NetworkManager.Singleton.IsServer) return;
        if (netStats == null) return;

        modAttack.damage -= (modAttack.damage * netStats.Strength.Value)/10;
        netStats.ServerApplyDamage(modAttack.damage);
        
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
