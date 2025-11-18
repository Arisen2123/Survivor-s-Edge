using UnityEngine;

[CreateAssetMenu]
public class IceArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        projectile.SpecialArrows.Clear();
        projectile.arrowType = ProjectileControl.SpecialArrowsType.IceA;
        projectile.refillArrows(ProjectileControl.SpecialArrowsType.IceA);
        projectile.SpecialArrowsNumber = arowsNumber;
    }
}
