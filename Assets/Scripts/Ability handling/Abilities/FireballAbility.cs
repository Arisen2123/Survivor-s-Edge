using UnityEngine;

[CreateAssetMenu]
public class FireballAbility : Ability
{
    [SerializeField] private GameObject fireballPrefab;
    private Homing fireballLogic;

    public override void Activate(GameObject parent)
    {
        GameObject projectile = Instantiate(fireballPrefab);
        projectile.transform.position = parent.transform.position;
        fireballLogic = projectile.GetComponent<Homing>();
        fireballLogic.AcquireTarget();
        
        if (fireballLogic.CheckTarget())
        {
            projectile.SetActive(true);
        }
        else
        {
            Debug.Log("No target found");
            currentCooldownTime = 0;
            state = AbilityState.ready;
            Destroy(projectile);
            // RefundMana(parent);
        }
        
    }

    public override bool CanActivate(GameObject parent)
    {
        if (fireballPrefab == null) return false;
        
        var homing = fireballPrefab.GetComponent<Homing>();
        if (homing == null) return false;

        return HomingTargeting.TryGetClosestTarget(parent.transform.position, homing.detectionRange, homing.enemyLayer,
            parent.transform, out _);
    }
}
