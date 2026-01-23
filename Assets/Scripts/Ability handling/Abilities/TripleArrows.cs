using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu]
public class TripleArrows : Ability
{
    public int arowsNumber;

    public override void Activate(GameObject parent)
    {
        ProjectileControl projectile = parent.GetComponent<ProjectileControl>();
        
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            projectile.GrantSpecialArrows(ProjectileControl.SpecialArrowsType.TripleA, arowsNumber);
            return;
        }
        
        projectile.SpecialArrows.Clear();
        projectile.arrowType = ProjectileControl.SpecialArrowsType.TripleA;
        projectile.refillArrows(ProjectileControl.SpecialArrowsType.TripleA);
        projectile.SpecialArrowsNumber = arowsNumber;
    }
}
