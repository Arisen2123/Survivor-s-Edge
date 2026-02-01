using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu]
public class ExplodingArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            projectile.GrantSpecialArrows(ProjectileControl.SpecialArrowsType.ExplosionA, arowsNumber);
            return;
        }
        
        projectile.SpecialArrows.Clear();
        projectile.arrowType = ProjectileControl.SpecialArrowsType.ExplosionA;
        projectile.refillArrows(ProjectileControl.SpecialArrowsType.ExplosionA);
        projectile.SpecialArrowsNumber = arowsNumber;
    }
}
