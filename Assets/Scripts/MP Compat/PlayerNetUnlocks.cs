using Unity.Netcode;
using UnityEngine;

public sealed class PlayerNetUnlocks : NetworkBehaviour
{
    public NetworkList<int> UnlockedIds { get; private set; }

    [SerializeField] private AbilityDatabase abilityDb;
    private PlayerNetStats stats;

    private void Awake()
    {
        UnlockedIds = new NetworkList<int>();
        stats = GetComponent<PlayerNetStats>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
    }
    
    public bool HasUnlocked(int id) => UnlockedIds.Contains(id);

    [ServerRpc]
    public void TryUnlockServerRpc(int abilityId, ServerRpcParams rpcParams = default)
    {
        if (abilityDb == null || stats == null) return;
        
        var ability = abilityDb.GetAbility(abilityId);
        if (ability == null) return;
        
        if (UnlockedIds.Contains(abilityId)) return;

        int cost = ability.abilityPointCost;
        if (stats.AbilityPoints.Value < cost) return;
        
        stats.AbilityPoints.Value -= cost;
        UnlockedIds.Add(abilityId);
    }
}
