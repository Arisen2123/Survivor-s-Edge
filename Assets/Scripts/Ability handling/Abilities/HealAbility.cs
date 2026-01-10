using UnityEngine;

[CreateAssetMenu]
public class HealAbility : Ability
{
    public float healAmount;
    private float intelligenceBonus;

    public override void Activate(GameObject parent)
    {
        Player m_Player = parent.GetComponent<Player>();
        intelligenceBonus = (float)stats.baseInt / 100;
        m_Player.AddHealth(healAmount + intelligenceBonus);
    }

    public override bool CanActivate(GameObject parent)
    {
        var net = parent.GetComponent<PlayerNetStats>();
        if (net != null) return net.Health.Value < net.MaxHealth.Value;
        
        var sp = parent.GetComponent<Player>();
        return sp != null && sp.playerHealth.value < sp.playerHealth.maxValue;
    }
}
