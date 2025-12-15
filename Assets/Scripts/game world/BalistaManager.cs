using System;
using Unity.Mathematics;
using UnityEngine;

public class BalistaManager : MonoBehaviour
{
    public Animator anim;
    public Vector2 direction;
    public float range;
    [SerializeField] private LayerMask PlayerLayer;
    [SerializeField] private GameObject[] PoisonArrow;
    //[SerializeField] private float coolDownAttack;
    //private float cooldownTimer = Mathf.Infinity;
    public void Update()
    {
        RaycastHit2D HitPlayer = Physics2D.Raycast(transform.position, direction, range, PlayerLayer);
        if (HitPlayer.collider is not null && anim.GetBool("isAttack") == false)
        {
            BalistaStartAttackAnim();
        }
        //cooldownTimer += Time.deltaTime;
        //Debug.DrawRay(transform.position, direction * range, Color.red, 60f);
    }

    public void SetBalistaDirection(Vector2 _dir)
    {
        direction = _dir;
    }

    public void BalistaStartAttackAnim()
    {
        anim.SetBool("isAttack", true);
        anim.SetTrigger("Attack");
    }
    
    public void BalistaEndAttackAnim()
    {
        anim.SetBool("isAttack", false);
        anim.ResetTrigger("Attack");
    }

    public void BalistaAttack()
    {
        Vector3 target = transform.position + (Vector3)direction;
        PoisonArrow[GetPoisonArrow()].GetComponent<ArrowProjectile>().SetDirection(target, transform.position);
        //cooldownTimer = 0;
    }

    private int GetPoisonArrow()
    {
        for (int i = 0; i < PoisonArrow.Length; i++)
        {
            if (!PoisonArrow[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
