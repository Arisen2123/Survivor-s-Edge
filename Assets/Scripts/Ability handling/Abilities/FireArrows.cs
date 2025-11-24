using UnityEngine;

[CreateAssetMenu]
public class FireArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        projectile.SpecialArrows.Clear();
        projectile.arrowType = ProjectileControl.SpecialArrowsType.FireA;
        projectile.refillArrows(ProjectileControl.SpecialArrowsType.FireA);
        projectile.SpecialArrowsNumber = arowsNumber;
    }
}
