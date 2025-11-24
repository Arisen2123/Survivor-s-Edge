using UnityEngine;

[CreateAssetMenu]
public class TripleArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        projectile.SpecialArrows.Clear();
        projectile.arrowType = ProjectileControl.SpecialArrowsType.TripleA;
        projectile.refillArrows(ProjectileControl.SpecialArrowsType.TripleA);
        projectile.SpecialArrowsNumber = arowsNumber;
    }
}
