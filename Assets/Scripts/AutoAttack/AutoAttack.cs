using System.Linq;
using UnityEngine;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.VisualScripting;

public class AutoAttack : NetworkBehaviour
{
    [SerializeField] private Transform EnemyPointer;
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
    public LayerMask wallLayer;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    
    void Start()
    {
        SR = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        if (IsNgoRunning && !IsOwner)
            return;
        
            Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
            if (enemiesInRange.Length == 0 || enemiesInRange.All(enemys => enemys.isTrigger)) 
                return;
            minDistance = Vector2.Distance(transform.position, enemiesInRange[0].transform.position);
            foreach (Collider2D enemy in enemiesInRange)
            {
                if (enemy.isTrigger) continue;
                
                float newMinDistance = Vector2.Distance(transform.position, enemy.transform.position);
                if (minDistance >= Vector2.Distance(transform.position, enemy.transform.position))
                {
                    minDistance = newMinDistance;
                    target = enemy.transform.position;
                }
            }
            
            ProjectileControl.target = target;
            if (anim.GetBool("isAttack") == false && anim.GetBool("isMoving") == false && cooldownTimer > coolDownAttack)
            {
                if (HasLineOfSight(transform.position, target))
                AttackPos(target);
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

    private bool HasLineOfSight(Vector2 start, Vector2 end)
    {
        RaycastHit2D hit = Physics2D.Linecast(start, end, wallLayer);
        return hit.collider == null;
    }

    
    
}
