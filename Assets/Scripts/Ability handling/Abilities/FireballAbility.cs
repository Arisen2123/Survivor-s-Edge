using UnityEngine;

[CreateAssetMenu]
public class FireballAbility : Ability
{
    [SerializeField] private GameObject fireballPrefab;
    private Homing fireballLogic;

    public override void Activate(GameObject parent)
    {
        if (!IsMultiplayer())
        {
            if (fireballPrefab == null) return;
            
            GameObject projectile = Instantiate(fireballPrefab);
            projectile.transform.position = parent.transform.position;
            
            fireballLogic = projectile.GetComponent<Homing>();
            if (fireballLogic != null)
            {
                fireballLogic.AcquireTargetSingleplayer();
                if (!fireballLogic.CheckTarget())
                {
                    Debug.Log("No target found");
                    currentCooldownTime = 0;
                    state = AbilityState.ready;
                    Destroy(projectile);
                }
            }
            return;
        }

        var caster = parent.GetComponent<MageAbilityNetCaster>();
        if (caster == null) return;

        if (caster.IsServer)
        {
            caster.ServerCastFireball(parent.transform.position);
        }
        else
        {
            caster.RequestSpawnFireballServerRpc(parent.transform.position);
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
