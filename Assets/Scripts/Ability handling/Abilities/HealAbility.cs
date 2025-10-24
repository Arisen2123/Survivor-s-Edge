using UnityEngine;

[CreateAssetMenu]
public class HealAbility : Ability
{
    public int healAmount;

    public override void Activate(GameObject parent)
    {
        Player m_Player = parent.GetComponent<Player>();
        m_Player.addHealth(healAmount);
    }
}
