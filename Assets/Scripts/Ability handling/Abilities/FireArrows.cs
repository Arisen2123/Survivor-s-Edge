using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu]
public class FireArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            projectile.GrantSpecialArrows(ProjectileControl.SpecialArrowsType.FireA, arowsNumber);
            return;
        }
        
        projectile.SpecialArrows.Clear();
        projectile.arrowType = ProjectileControl.SpecialArrowsType.FireA;
        projectile.refillArrows(ProjectileControl.SpecialArrowsType.FireA);
        projectile.SpecialArrowsNumber = arowsNumber;
    }
}
