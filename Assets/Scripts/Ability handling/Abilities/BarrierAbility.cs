using UnityEngine;

[CreateAssetMenu]
public class BarrierAbility : Ability
{
    public int barrierAmount;
    private int intelligenceBonus;
    [SerializeField] private GameObject m_BarrierPrefab;
    private GameObject m_Barrier;

    public override void Activate(GameObject parent)
    {
        var stats = parent.GetComponent<PlayerStatsFacade>();
        PlayerHealthSystem player = parent.GetComponent<PlayerHealthSystem>();
        
        if (IsMultiplayer())
        {
            if (stats.netStats.Shield.Value > barrierAmount) return;
            
            intelligenceBonus = barrierAmount * (stats.netStats.Intelligence.Value / 5);
            
            stats.ApplyShield(barrierAmount + intelligenceBonus);
            return;
        }
        
        if (player.shieldHealth > barrierAmount) return;
        
        m_Barrier = Instantiate(m_BarrierPrefab, player.transform.position, player.transform.rotation,
            player.transform);
        
        intelligenceBonus = barrierAmount * (spStats.baseInt / 5);
        
        stats.ApplyShield(barrierAmount + intelligenceBonus);
    }
}
