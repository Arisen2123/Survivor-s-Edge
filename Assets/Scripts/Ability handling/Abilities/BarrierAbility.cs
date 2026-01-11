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
            if (stats.netStats.Shield.Value <= 0)
            {
                m_Barrier = Instantiate(m_BarrierPrefab, player.transform.position, player.transform.rotation,
                    player.transform);
            }

            intelligenceBonus = stats.netStats.Intelligence.Value / 100;
        }
        else
        {
            if (player.shieldHealth <= 0)
            {
                m_Barrier = Instantiate(m_BarrierPrefab, player.transform.position, player.transform.rotation,
                    player.transform);
            }
            
            intelligenceBonus = spStats.baseInt / 100;
        }
        
        stats.ApplyShield(barrierAmount + intelligenceBonus);
    }
}
