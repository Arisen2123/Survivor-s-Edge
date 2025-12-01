using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class MeleeEnemyFSM : MonoBehaviour
{
    public EnemyState currentState;
    public NavMeshAgent agent;
    public Animator anim;
    public Transform[] lista_punkow;
    public LayerMask playerLayer;
    private int currentPoint = 0;
    private PolygonCollider2D EnemyFOV;
    public PolygonCollider2D AttackCollider;
    public Transform playerTrack;
    public float coolDownAttack;
    private bool canAttack = true;
    private float distance;
    private bool isAttacking = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        EnemyFOV = GetComponent<PolygonCollider2D>();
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
        Attack
    }

    private void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance <= 0.2f)
        {
            agent.SetDestination(lista_punkow[currentPoint % lista_punkow.Length].position);
            EnemyAnimController(lista_punkow[currentPoint % lista_punkow.Length].position);
            currentPoint ++;
        }
        /*
        Collider2D[] playerInRange = Physics2D.OverlapCircleAll(transform.position, 4f, playerLayer);
        if (playerInRange.Length != 0)
        {
            agent.ResetPath();
            currentState = EnemyState.PlayerInRange;
        }
        */
    }

    private void PlayerInRange()
    { 
        distance = Vector2.Distance(transform.position, playerTrack.position);
        if (distance > 1)
        {
            agent.isStopped = false;
            agent.SetDestination(playerTrack.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }

    private void EnemyAnimController(Vector3 DestinationPoint)
    {
        Vector2 animMovement = (DestinationPoint - transform.position).normalized;
        Vector2[] EnemyFovPoints = EnemyFOV.GetPath(0);
        if (math.abs(animMovement.x) > math.abs(animMovement.y))
        {
            anim.SetFloat("VerticalMove", 0);
            if (animMovement.x > 0)
            {
                anim.SetFloat("HorizontalMove", 1);
                EnemyFovPoints[1] = new Vector2(4, 4);
                EnemyFovPoints[2] = new Vector2(4, -4);
            }
            else
            {
                anim.SetFloat("HorizontalMove", -1);
                EnemyFovPoints[1] = new Vector2(-4, 4);
                EnemyFovPoints[2] = new Vector2(-4, -4);
            }
        }
        else
        {
            anim.SetFloat("HorizontalMove", 0);
            if (animMovement.y > 0)
            {
                anim.SetFloat("VerticalMove", 1);
                EnemyFovPoints[1] = new Vector2(4, 4);
                EnemyFovPoints[2] = new Vector2(-4, 4);
            }
            else
            {
                anim.SetFloat("VerticalMove", -1);
                EnemyFovPoints[1] = new Vector2(-4, -4);
                EnemyFovPoints[2] = new Vector2(4, -4);
            }
        }
        EnemyFOV.SetPath(0, EnemyFovPoints);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>() != null)
        {
            agent.ResetPath();
            playerTrack = other.transform;
            currentState = EnemyState.PlayerInRange;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<Player>() != null)
        {
            EnemyAnimController(playerTrack.position);
            playerTrack = other.transform;
            distance = Vector2.Distance(transform.position, playerTrack.position);
            if (distance < 1.1f && canAttack)
            {
                StartCoroutine(AttackCooldown());
                currentState = EnemyState.Attack;
            }
            else
            {
                currentState = EnemyState.PlayerInRange;
            }
        }
    }

    private void Attack()
    {
        if (!isAttacking)
        {
            isAttacking = true;
            //Debug.Log("attack");
            anim.SetBool("isAttackAnim", true);
            anim.SetTrigger("AttackAnim");
            anim.SetFloat("AttackHorizontal", anim.GetFloat("HorizontalMove"));
            anim.SetFloat("AttackVertical", anim.GetFloat("VerticalMove"));
        }
    }

    public void AttackEndEnemy()
    {
        //Debug.Log("koniec ataku");
        anim.SetBool("isAttackAnim", false);
        anim.ResetTrigger("AttackAnim");
        anim.SetFloat("AttackHorizontal", 0);
        anim.SetFloat("AttackVertical", 0);
        isAttacking = false;
        AttackCollider.enabled = false;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Player>() != null)
        {
            //agent.ResetPath();
            currentState = EnemyState.Patrol;
        }
    }

    IEnumerator AttackCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(coolDownAttack);
        canAttack = true;
    }

    public void ActiveAttackCollider()
    {
        AttackCollider.enabled = true;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, 4f);
    }
}
