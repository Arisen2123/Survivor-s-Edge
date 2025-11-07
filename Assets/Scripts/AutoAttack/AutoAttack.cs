using UnityEngine;
using Unity.Mathematics;
using Unity.VisualScripting;

public class AutoAttack : MonoBehaviour
{
    [SerializeField] private Transform EnemyPointer;
    [SerializeField] private GameObject[] arrows;
    private Vector3 target;
    public float attackRange = 1.5f;
    private Transform enemyTarget;
    public LayerMask enemyLayer;
    public Animator anim;
    private float minDistance = 0;
    private string PointedEnemy;
    public float coolDownAttack;
    private float cooldownTimer = Mathf.Infinity;
    private SpriteRenderer SR;
    
    void Start()
    {
        SR = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
            Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
            if (enemiesInRange.Length == 0) 
                return;
            minDistance = Vector2.Distance(transform.position, enemiesInRange[0].transform.position);
            foreach (Collider2D enemy in enemiesInRange)
            {
                float newMinDistance = Vector2.Distance(transform.position, enemy.transform.position);
                if (minDistance >= Vector2.Distance(transform.position, enemy.transform.position))
                {
                    minDistance = newMinDistance;
                    target = enemy.transform.position;
                }
            }
            EnemyPointer.transform.position = target;
            if (anim.GetBool("isAttack") == false && anim.GetBool("isMoving") == false && cooldownTimer > coolDownAttack)
            {
                AttackPos(EnemyPointer.transform.position);
            }
            cooldownTimer += Time.deltaTime;
    }
    
    private void AttackPos(Vector3 target)
    {
        Vector2 animAttack = (target - transform.position).normalized;
        //ArrowPointer.transform.position = new Vector3(target.x, target.y, 0);
        if (math.abs(animAttack.x) > math.abs(animAttack.y))
        {
            anim.SetBool("isAttack", true);
            anim.SetTrigger("AttackSide");
            //Debug.Log(animAttack.x < 0);
            if (animAttack.x < 0)
                //transform.localScale = new Vector3(1, 1, 1);
                SR.flipX = false;
            else
            {
                //transform.localScale = new Vector3(-1, 1, 1);
                SR.flipX = true;
            }
        }
        else
        {
            anim.SetBool("isAttack", true);
            if (animAttack.y > 0)
            {
                anim.SetTrigger("AttackUp");
            }
            if (animAttack.y < 0)
            {
                anim.SetTrigger("AttackDown");
            }   
        }
        cooldownTimer = 0;
    }

    public void ArrowShoot()
    {
        arrows[BaseArrow()].GetComponent<ArrowProjectile>().SetDirection(EnemyPointer.transform.position, transform.position);
    }

    private int BaseArrow()
    {
        for (int i = 0; i < arrows.Length; i++)
        {
            if (!arrows[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    
}
