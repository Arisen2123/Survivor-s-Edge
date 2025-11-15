using UnityEngine;

[CreateAssetMenu]
public class FireArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        //Player m_Player = parent.GetComponent<Player>();
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        projectile.SpecialArrowsNumber += arowsNumber;
    }
}
