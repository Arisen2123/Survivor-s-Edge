using UnityEngine;

[CreateAssetMenu]
public class HealAbility : Ability
{
    public int healAmount;
    private float intelligenceBonus;

    public override void Activate(GameObject parent)
    {
        var stats = parent.GetComponent<PlayerStatsFacade>();
        if (IsMultiplayer())
        {
            intelligenceBonus = (float)stats.netStats.Intelligence.Value / 100;
        }
        else
        {
            intelligenceBonus = (float)spStats.baseInt / 100;
        }
        
        stats.Heal(healAmount + intelligenceBonus);
    }

    public override bool CanActivate(GameObject parent)
    {
        var net = parent.GetComponent<PlayerNetStats>();
        if (net != null) return net.Health.Value < net.MaxHealth.Value;
        
        var sp = parent.GetComponent<Player>();
        return sp != null && sp.playerHealth.value < sp.playerHealth.maxValue;
    }
}
