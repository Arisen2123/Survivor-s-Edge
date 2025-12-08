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
        PlayerHealthSystem player = parent.GetComponent<PlayerHealthSystem>();
        if (player.shieldHealth <= 0)
            m_Barrier = Instantiate(m_BarrierPrefab, player.transform.position, player.transform.rotation,
                player.transform);
        intelligenceBonus = stats.baseInt / 100;
        player.shieldHealth = barrierAmount + intelligenceBonus;
    }
}
