using UnityEngine;
using System.Collections.Generic;

public class ProjectileControl : MonoBehaviour
{
    [SerializeField] private GameObject[] projectiles;
    [SerializeField] private Transform target;
    [SerializeField] private Animator anim;
    [SerializeField] public List<GameObject> SpecialArrows;
    [SerializeField] private GameObject fireArrowsHolder;
    [SerializeField] private GameObject IceArrowsHolder;
    [SerializeField] private GameObject TripleArrowsHolder;
    public SpecialArrowsType arrowType;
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
    
    public enum SpecialArrowsType
    {
        FireA,
        IceA,
        TripleA
    }

    public void refillArrows(SpecialArrowsType arrowType)
    {
        if (arrowType == SpecialArrowsType.FireA)
        {
            Transform _fireArrowHolder = fireArrowsHolder.transform;
            foreach (Transform arrow in _fireArrowHolder)
            {
                SpecialArrows.Add(arrow.gameObject);
            }
        }
        if (arrowType == SpecialArrowsType.IceA)
        {
            Transform _iceArrowHolder = IceArrowsHolder.transform;
            foreach (Transform arrow in _iceArrowHolder)
            {
                SpecialArrows.Add(arrow.gameObject);
            }
        }
        if (arrowType == SpecialArrowsType.TripleA)
        {
            Transform _TripleArrowHolder = TripleArrowsHolder.transform;
            foreach (Transform arrow in _TripleArrowHolder)
            {
                SpecialArrows.Add(arrow.gameObject);
            }
        }
    }
}
