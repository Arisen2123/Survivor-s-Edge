using UnityEngine;

[CreateAssetMenu]
public class HealAbility : Ability
{
    public float healAmount;
    private float intelligenceBonus;

    public override void Activate(GameObject parent)
    {
        Player m_Player = parent.GetComponent<Player>();
        intelligenceBonus = intelligenceStat.value / 100;
        m_Player.AddHealth(healAmount + intelligenceBonus);
    }
}
