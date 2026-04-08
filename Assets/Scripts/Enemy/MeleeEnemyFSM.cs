using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using Unity.Netcode;

public class MeleeEnemyFSM : NetworkBehaviour
{
    public int expWorth;
    public EnemyState currentState;
    public NavMeshAgent agent;
    public Animator anim;
    //public Transform[] lista_punkow;
    public Vector3[] losowePunkty;
    public LayerMask playerLayer;
    private int currentPoint = 0;
    [HideInInspector] public CapsuleCollider2D capsuleCollider;
    [HideInInspector] public PolygonCollider2D EnemyFOV;
    public PolygonCollider2D AttackCollider;
    public Transform playerTrack;
    public float coolDownAttack;
    private bool canAttack = true;
    private float distance;
    private bool isAttacking = false;
    private bool inAttackAnim = false;
    public float meleeEnemyMovementSpeed = 1.8f;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void GenPatrol()
    {
        losowePunkty = GetComponent<PatrolPoint>().GetPatrolPoints(3);
        foreach (var p in losowePunkty)
        {
            //Debug.Log(p);
        }
    }

    void Start()
    {
        GenPatrol();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        EnemyFOV = GetComponent<PolygonCollider2D>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        currentState = EnemyState.Patrol;
        agent.speed = meleeEnemyMovementSpeed;
        capsuleCollider = GetComponent<CapsuleCollider2D>();
    }
    
    void Update()
    {
        if (currentState == EnemyState.isDefeat && !capsuleCollider.enabled) return;
        if (!IsNgoRunning)
        {
            TickAi();
            return;
        }
        
        if (!NetworkManager.Singleton.IsServer) return;
        
        TickAi();
    }

    private void TickAi()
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
            case EnemyState.ChasePlayer:
                ChasePlayer();
                break;
            case EnemyState.isDefeat:
                isDefeat();
                break;
        }
    }
    public enum EnemyState
    {
        Patrol,
        PlayerInRange,
        Attack,
        ChasePlayer,
        isDefeat
    }

    private void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance <= 0.2f)
        {
            agent.SetDestination(losowePunkty[currentPoint % losowePunkty.Length]);
            EnemyAnimController(losowePunkty[currentPoint % losowePunkty.Length]);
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
        if (distance > 1.1f)
        {
            agent.SetDestination(playerTrack.position);
        }
        else
        {
            agent.ResetPath();
        }
    }

    private void EnemyAnimController(Vector3 DestinationPoint)
    {
        if (currentState == EnemyState.isDefeat) return;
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
        if (currentState == EnemyState.isDefeat) return;
        if (other.GetComponent<Player>() != null)
        {
            agent.ResetPath();
            playerTrack = other.transform;
            currentState = EnemyState.PlayerInRange;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (currentState == EnemyState.isDefeat) return;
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

    public void ChasePlayer()
    {
        //if (currentState != EnemyState.Patrol) return;
        if (currentState == EnemyState.isDefeat) return;
        Collider2D player = Physics2D.OverlapCircle(transform.position, 8f, playerLayer);
        if (player != null)
        {
            agent.SetDestination(player.transform.position);
            EnemyAnimController(player.transform.position);
        }
        else
        {
            currentState = EnemyState.Patrol;
            agent.ResetPath();
        }
    }

    private void Attack()
    {
        if (!isAttacking)
        {
            isAttacking = true;
            //Debug.Log("attack");
            inAttackAnim = true;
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
        inAttackAnim = false;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (currentState == EnemyState.isDefeat) return;
        if (inAttackAnim) return;
        if (other.GetComponent<Player>() != null)
        {
            currentState = EnemyState.Patrol;
        }
    }

    private void isDefeat()
    {
        if (capsuleCollider.enabled)
            capsuleCollider.enabled = false;
        if (agent.enabled)
        {
            agent.isStopped = true;
            agent.enabled = false; 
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
    
    private void EnemyDisable()
    {
        DespawnOrDestroy();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, 5f);
    }
    
    private void DespawnOrDestroy()
    {
        if (IsNgoRunning) gameObject.GetComponent<NetDispawnOnHit>().Despawn();
        else
        {
            Destroy(gameObject);
        }
    }
}
