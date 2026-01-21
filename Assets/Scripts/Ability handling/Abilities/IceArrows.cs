using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu]
public class IceArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            projectile.GrantSpecialArrows(ProjectileControl.SpecialArrowsType.IceA, arowsNumber);
            return;
        }
        
        projectile.SpecialArrows.Clear();
        projectile.arrowType = ProjectileControl.SpecialArrowsType.IceA;
        projectile.refillArrows(ProjectileControl.SpecialArrowsType.IceA);
        projectile.SpecialArrowsNumber = arowsNumber;
    }
}
