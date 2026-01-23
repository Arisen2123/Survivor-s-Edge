using UnityEngine;

public class BalistaManager : MonoBehaviour
{
    public Animator anim;
    public Vector2 direction;
    public float range;
    [SerializeField] private LayerMask playerLayer;
    public void Update()
    {
        RaycastHit2D hitPlayer = Physics2D.Raycast(transform.position, direction, range, playerLayer);
        if (hitPlayer.collider is not null && anim.GetBool("isAttack") == false)
        {
            BalistaStartAttackAnim();
        }
    }

    public void SetBalistaDirection(Vector2 dir)
    {
        direction = dir;
    }

    private void BalistaStartAttackAnim()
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
        GameObject arrow = PoisonArrowPool.PoisonArrowHolder.GetPoisonArrow();
        if (arrow is null) return;
        Vector3 target = transform.position + (Vector3)direction;
        arrow.GetComponent<ArrowProjectile>().SetDirection(target, transform.position);
    }
}
