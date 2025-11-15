using UnityEngine;

public class ProjectileControl : MonoBehaviour
{
    [SerializeField] private GameObject[] projectiles;
    [SerializeField] private Transform target;
    [SerializeField] private Animator anim;
    [SerializeField] private GameObject[] SpecialArrows;
    public int SpecialArrowsNumber = 0;
    public void ArrowShoot()
    {
        if(SpecialArrowsNumber == 0) projectiles[GetProjectile()].GetComponent<ArrowProjectile>().SetDirection(target.transform.position, transform.position);
        else
        {
            SpecialArrows[GetProjectile()].GetComponent<ArrowProjectile>().SetDirection(target.transform.position, transform.position);
            SpecialArrowsNumber--;
        }
    }
    
    public void MagicShoot()
    {
        projectiles[GetProjectile()].GetComponent<MagicalProjectile>().SetDirection(target.transform.position, transform.position);
    }

    private int GetProjectile()
    {
        for (int i = 0; i < projectiles.Length; i++)
        {
            if (!projectiles[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    
    public void AttackEnd()
    {
        anim.SetBool("isAttack", false);
        if (anim.GetBool("isMoving") == false) GetComponent<SpriteRenderer>().flipX = false;
        anim.ResetTrigger("AttackDown");
        anim.ResetTrigger("AttackUp");
        anim.ResetTrigger("AttackSide");
    }
}
