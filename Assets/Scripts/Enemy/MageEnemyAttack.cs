using UnityEngine;

public class MageEnemyAttack : MonoBehaviour
{
    [SerializeField] private GameObject[] projectiles;

    public void PoisonMagicProjectile()
    {
        //Debug.Log("strzał");
        Vector3 target = GetComponent<MageEnemyFSM>().playerPosition();
        projectiles[GetPoisonProjectile()].GetComponent<EnemyProjectiles>().SetDirection(target, transform.position);
    }
    private int GetPoisonProjectile()
    {
        for (int i = 0; i < projectiles.Length; i++)
        {
            if (!projectiles[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
