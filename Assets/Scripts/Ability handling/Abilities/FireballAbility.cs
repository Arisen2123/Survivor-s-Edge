using UnityEngine;

[CreateAssetMenu]
public class FireballAbility : Ability
{
    [SerializeField] private GameObject fireballPrefab;

    public override void Activate(GameObject parent)
    {
        GameObject projectile = Instantiate(fireballPrefab);
        projectile.transform.position = parent.transform.position;
    }

}
