using UnityEngine;

public class MageEnemyAttack : MonoBehaviour
{
    [SerializeField] private GameObject[] projectiles;

    public void PoisonMagicProjectile()
    {
        GameObject poisonBolt = PoisonboltPool.poisonBoltHolder.GetPoisonbolt();
        if (poisonBolt is null) return;
        Vector3 target = GetComponent<MageEnemyFSM>().playerPosition();
        poisonBolt.GetComponent<EnemyProjectiles>().SetDirection(target, transform.position);
    }

}
