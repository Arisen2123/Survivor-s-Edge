using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class MageEnemyFSM : MonoBehaviour
{
    public EnemyState currentState;
    public NavMeshAgent agent;
    public Animator anim;
    public Vector3[] losowePunkty;
    public LayerMask playerLayer;
    public LayerMask obstacleLayer;
    public Transform playerTrack;
    public float coolDownAttack;
    private int currentPoint = 0;
    private bool canAttack = true;
    private float distance;
    private bool isAttacking = false;
    private int AnimIdleNumber = 0;
    public float patrolWaitTime = 5f;
    private bool isWaiting = false;
    private Coroutine patrolCoroutine;
    

    void Start()
    {
        losowePunkty = GetComponent<PatrolPoint>().GetPatrolPoints(2);
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        currentState = EnemyState.Patrol;
    }
    
    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Patrol:
                Patrol();
                break;
            case EnemyState.PlayerInRange:
                PlayerInRange();
                break;
            case EnemyState.Attack:
                Attack();
                break;
        }
    }
    public enum EnemyState
    {
        Patrol,
        PlayerInRange,
        Attack,
    }

    private void Patrol()
    { 
        Collider2D player = Physics2D.OverlapCircle(transform.position, 5f, playerLayer);
        if (player != null)
        {
            StopCoroutine(patrolCoroutine);
            playerTrack = player.transform;
            agent.ResetPath();
            anim.SetBool("StopIdle", false);
            currentState = EnemyState.PlayerInRange;
        }
        else
        {
            if (!isWaiting) patrolCoroutine = StartCoroutine(WaitAndGoNext());
        }
    }
    
    private IEnumerator WaitAndGoNext()
    {
        if (currentState != EnemyState.Patrol)
            yield break;
        isWaiting = true;
        anim.SetBool("StopIdle", false);
        yield return new WaitForSeconds(patrolWaitTime);
        agent.SetDestination(losowePunkty[currentPoint % losowePunkty.Length]);
        EnemyAnimController(losowePunkty[currentPoint % losowePunkty.Length]);
        anim.SetBool("StopIdle", true);
        currentPoint ++;
        isWaiting = false;
    }

    private void PlayerInRange()
    {
        Collider2D player = Physics2D.OverlapCircle(transform.position, 5f, playerLayer);
        if (player == null)
        {
            currentState = EnemyState.Patrol;
            return;
        }
        playerTrack = player.transform;
        float distance = (playerTrack.position - transform.position).magnitude;
        Vector2 direction = (playerTrack.position - transform.position).normalized;
        int combinedMask = playerLayer | obstacleLayer;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, combinedMask);
        if (hit.collider != null && hit.collider.transform == playerTrack)
        {
            if (distance <= 5f)
            {
                Debug.Log("atak - gracz widoczny");
            }
            return;
        }
        Debug.Log("przeszkoda");
        currentState = EnemyState.Patrol;
    }

    private void EnemyAnimController(Vector3 DestinationPoint)
    {
        Vector2 animMovement = (DestinationPoint - transform.position).normalized;
        if (math.abs(animMovement.x) > math.abs(animMovement.y))
        {
            anim.SetFloat("VerticalMove", 0);
            if (animMovement.x > 0)
            {
                anim.SetFloat("HorizontalMove", 1);
            }
            else
            {
                anim.SetFloat("HorizontalMove", -1);
            }
        }
        else
        {
            anim.SetFloat("HorizontalMove", 0);
            if (animMovement.y > 0)
            {
                anim.SetFloat("VerticalMove", 1);
            }
            else
            {
                anim.SetFloat("VerticalMove", -1);
            }
        }
    }

    private void Attack()
    {
        if (!isAttacking)
        {
            Debug.Log("Attack");
            isAttacking = true;
            anim.SetBool("AttackEnd", false);
            anim.SetTrigger("AttackAnim");
        }
    }

    public void AttackEndEnemy()
    {
        //Debug.Log("koniec ataku");
        anim.SetBool("AttackEnd", true);
        anim.ResetTrigger("AttackAnim");
        anim.SetFloat("AttackHorizontal", 0);
        anim.SetFloat("AttackVertical", 0);
        isAttacking = false;
        currentState = EnemyState.PlayerInRange;
    }

    IEnumerator AttackCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(coolDownAttack);
        canAttack = true;
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, 5f);
    }
}
