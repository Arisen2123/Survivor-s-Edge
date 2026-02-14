using Unity.Netcode;
using UnityEngine;

public sealed class PlayerNetStatUpgrades : NetworkBehaviour
{
    public const int MaxTotalSpent = 13;
    public const int StartBonus = 1;
    public const int MinBonus = 0;
    public const int MaxBonusPerStat = 6;
    
    public NetworkVariable<int> BonusVit = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> BonusStr = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> BonusDex = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> BonusInt = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> BonusCrit = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    public NetworkVariable<int> SpentPoints = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    [Header("Base stats (session base)")]
    [SerializeField] private int baseVit = 0;
    [SerializeField] private int baseStr = 0;
    [SerializeField] private int baseDex = 0;
    [SerializeField] private int baseInt = 0;
    [SerializeField] private int baseCrit = 0;
    
    private PlayerNetStats netStats;

    private void Awake()
    {
        netStats = GetComponent<PlayerNetStats>();
    }
    
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        if (netStats == null) return;

        baseVit = netStats.Vitality.Value;
        baseStr = netStats.Strength.Value;
        baseDex = netStats.Agility.Value;
        baseInt = netStats.Intelligence.Value;
        baseCrit = netStats.CriticalChance.Value;
        
        if (BonusVit.Value == 0 && BonusStr.Value == 0 && BonusDex.Value == 0 && BonusInt.Value == 0 && BonusCrit.Value == 0 && SpentPoints.Value == 0)
        {
            BonusVit.Value = StartBonus;
            BonusStr.Value = StartBonus;
            BonusDex.Value = StartBonus;
            BonusInt.Value = StartBonus;
            BonusCrit.Value = StartBonus;
            SpentPoints.Value = 5;
        }
    
        RecomputeSpentPointsServer();
        ApplyToNetStats();
    }
    

    private void RecomputeSpentPointsServer()
    {
        if (!IsServer) return;
        
        int spent = Mathf.Clamp(BonusVit.Value, 0, MaxBonusPerStat) +
                    Mathf.Clamp(BonusStr.Value, 0, MaxBonusPerStat) +
                    Mathf.Clamp(BonusDex.Value, 0, MaxBonusPerStat) +
                    Mathf.Clamp(BonusInt.Value, 0, MaxBonusPerStat) +
                    Mathf.Clamp(BonusCrit.Value, 0, MaxBonusPerStat);

        SpentPoints.Value = spent;
    }
    
    public void ApplyToNetStats()
    {
        if (!IsServer) return;
        if (netStats == null) return;

        netStats.Vitality.Value = baseVit + BonusVit.Value;
        netStats.Strength.Value = baseStr + BonusStr.Value;
        netStats.Agility.Value = baseDex + BonusDex.Value;
        netStats.Intelligence.Value = baseInt + BonusInt.Value;
        netStats.CriticalChance.Value = baseCrit + BonusCrit.Value;
        
        netStats.ServerRecomputeDerivedMax();
    }
    
    public void ApplyDeathPenaltyServer(int vitLoss, int strLoss, int dexLoss, int intLoss, int critLoss)
    {
        if (!IsServer) return;
        if (netStats == null) return;
        Debug.LogWarning($"vit: {BonusVit.Value  - vitLoss}, str: {BonusStr.Value  - strLoss}, dex: {BonusDex.Value  - dexLoss}, int: {BonusInt.Value  - intLoss}, crit: {BonusCrit.Value - critLoss}");

        BonusVit.Value  = Mathf.Clamp(BonusVit.Value  - vitLoss,  MinBonus, MaxBonusPerStat);
        BonusStr.Value  = Mathf.Clamp(BonusStr.Value  - strLoss,  MinBonus, MaxBonusPerStat);
        BonusDex.Value  = Mathf.Clamp(BonusDex.Value  - dexLoss,  MinBonus, MaxBonusPerStat);
        BonusInt.Value  = Mathf.Clamp(BonusInt.Value  - intLoss,  MinBonus, MaxBonusPerStat);
        BonusCrit.Value = Mathf.Clamp(BonusCrit.Value - critLoss, MinBonus, MaxBonusPerStat);
        

        RecomputeSpentPointsServer();
        

        ApplyToNetStats();
    }
    
    [ServerRpc]
    public void RequestChangeStatServerRpc(int statIndex, int delta)
{
    if (netStats == null) return;
    if (delta != 1 && delta != -1) return;
    
    int current = statIndex switch
    {
        0 => BonusVit.Value,
        1 => BonusStr.Value,
        2 => BonusDex.Value,
        3 => BonusInt.Value,
        4 => BonusCrit.Value,
        _ => int.MinValue
    };
    if (current == int.MinValue) return;
    
    if (delta == 1 && current >= MaxBonusPerStat) return;
    if (delta == -1 && current <= MinBonus) return;


    if (delta == 1)
    {
        if (SpentPoints.Value >= MaxTotalSpent) return;
        if (netStats.AbilityPoints.Value <= 0) return;
    }

    switch (statIndex)
    {
        case 0: BonusVit.Value += delta; break;
        case 1: BonusStr.Value += delta; break;
        case 2: BonusDex.Value += delta; break;
        case 3: BonusInt.Value += delta; break;
        case 4: BonusCrit.Value += delta; break;
        default: return;
    }
    
    int beforeSpent = SpentPoints.Value;
    RecomputeSpentPointsServer();
    int afterSpent = SpentPoints.Value;
    
    if (afterSpent > MaxTotalSpent)
    {
        switch (statIndex)
        {
            case 0: BonusVit.Value -= delta; break;
            case 1: BonusStr.Value -= delta; break;
            case 2: BonusDex.Value -= delta; break;
            case 3: BonusInt.Value -= delta; break;
            case 4: BonusCrit.Value -= delta; break;
        }
        RecomputeSpentPointsServer();
        return;
    }
    
    int spentDelta = afterSpent - beforeSpent;
    netStats.AbilityPoints.Value -= spentDelta;

    ApplyToNetStats();
}

    [ServerRpc]
    public void ResetAllServerRpc()
    {
        if (netStats == null) return;

        int beforeSpent = SpentPoints.Value;

        BonusVit.Value = StartBonus;
        BonusStr.Value = StartBonus;
        BonusDex.Value = StartBonus;
        BonusInt.Value = StartBonus;
        BonusCrit.Value = StartBonus;

        RecomputeSpentPointsServer();
        int afterSpent = SpentPoints.Value;

        int spentDelta = afterSpent - beforeSpent;
        netStats.AbilityPoints.Value -= spentDelta;

        ApplyToNetStats();
    }
}
