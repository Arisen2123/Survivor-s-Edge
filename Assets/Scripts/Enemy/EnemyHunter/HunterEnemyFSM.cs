using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;

public class HunterEnemyFSM : NetworkBehaviour
{
    public int expWorth;
    public EnemyState currentState;
    public NavMeshAgent agent;

    public Animator anim;

    //public Transform[] lista_punkow;
    public Vector3[] losowePunkty;
    public LayerMask playerLayer;
    public LayerMask WallsLayer;

    //private int currentPoint = 0;

    public BoxCollider2D AttackCollider;
    public SpriteRenderer AttackVisual;
    public List<GameObject> Daggers;
    public Transform playerTrack;
    public float coolDownAttack;
    private float cooldownTimerAttack = Mathf.Infinity;
    private float distance;
    private bool isAttacking = false;
    //private bool inAttackAnim = false;
    public float meleeEnemyMovementSpeed = 1.8f;
    private CapsuleCollider2D capsuleCollider;
    

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    public NetworkVariable<NetworkObjectReference> TargetRef =
        new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private void NextPatrolPoint()
    {
        losowePunkty = GetComponent<PatrolPoint>().GetPatrolPoints(1);
    }
    
    public override void OnDestroy()
    {
        if (IsNgoRunning)
            TargetRef.OnValueChanged -= OnTargetChanged;
        
        base.OnDestroy();
    }

    private void OnTargetChanged(NetworkObjectReference oldRef, NetworkObjectReference newRef)
    {
        playerTrack = ResolveTargetTransform(newRef);
    }

    private Transform ResolveTargetTransform(NetworkObjectReference r)
    {
        if (r.TryGet(out var no) && no != null) return no.transform;
        return null;
    }

    void Start()
    {
        NextPatrolPoint();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        //EnemyFOV = GetComponent<PolygonCollider2D>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        currentState = EnemyState.Patrol;
        agent.speed = meleeEnemyMovementSpeed;
        capsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    void Update()
    {
        if (currentState == EnemyState.IsDefeat && !capsuleCollider.enabled) return; 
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
            case EnemyState.Attack:
                Attack();
                break;
            case EnemyState.ChasePlayer:
                ChasePlayer();
                break;
            case EnemyState.Wait:
                Wait();
                break;
            case EnemyState.IsDefeat:
                isDefeat();
                break;
        }
        cooldownTimerAttack += Time.deltaTime;
    }

    public enum EnemyState
    {
        Patrol,
        Attack,
        ChasePlayer,
        Wait,
        IsDefeat
    }

    private void Patrol()
    {
        if (PlayerInRange())
        {
            if (currentState == EnemyState.IsDefeat) return;
            currentState = EnemyState.ChasePlayer;
        }

        if (!agent.pathPending && agent.remainingDistance <= 0.2f)
        {
            NextPatrolPoint();
            agent.SetDestination(losowePunkty[0]);
            EnemyAnimController(losowePunkty[0]);
        }
    }


    private bool PlayerInRange()
    {
        Collider2D player = Physics2D.OverlapCircle(transform.position, 5f, playerLayer);

        if (player == null)
        {
            if (IsNgoRunning && NetworkManager.Singleton.IsServer && TargetRef != null)
            {
                TargetRef.Value = default;
            }

            playerTrack = null;
            return false;
        }

        playerTrack = player.transform;

        if (IsNgoRunning && NetworkManager.Singleton.IsServer)
        {
            var no = playerTrack.GetComponent<NetworkObject>();
            if (no != null && no.IsSpawned)
                TargetRef.Value = no;
            else
                TargetRef.Value = default;
        }

        float distance = (playerTrack.position - transform.position).magnitude;
        Vector2 direction = (playerTrack.position - transform.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, WallsLayer);
        Debug.DrawRay(transform.position, direction * distance, Color.red);
        if (hit.collider is not null)
        {
            return false;
        }

        if (distance <= 5f)
        {
            return true;
        }

        return false;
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

    public void ChasePlayer()
    {
        if (currentState == EnemyState.IsDefeat) return;
        Collider2D player = Physics2D.OverlapCircle(transform.position, 8f, playerLayer);
        if (player != null)
        {
            if (cooldownTimerAttack > coolDownAttack && Daggers.Count != 0)
            {
                float distance = (playerTrack.position - transform.position).magnitude;
                Vector2 direction = (playerTrack.position - transform.position).normalized;
                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, WallsLayer);
                if (hit.collider == null && distance <= 5f)
                {
                    currentState = EnemyState.Attack;
                    cooldownTimerAttack = 0;
                }
            }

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
            //inAttackAnim = true;
            anim.SetBool("isAttackAnim", true);
            anim.SetTrigger("AttackAnim");
            anim.SetFloat("AttackHorizontal", anim.GetFloat("HorizontalMove"));
            anim.SetFloat("AttackVertical", anim.GetFloat("VerticalMove"));
        }
    }

    public void AttackEndEnemyHunter()
    {
        anim.SetBool("isAttackAnim", false);
        anim.ResetTrigger("AttackAnim");
        anim.SetFloat("AttackHorizontal", 0);
        anim.SetFloat("AttackVertical", 0);
        isAttacking = false;
        AttackCollider.enabled = false;
        AttackVisual.enabled = false;
        //inAttackAnim = false;
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (currentState == EnemyState.IsDefeat) return;
        if (other.GetComponent<Player>() != null)
        {
            EnemyAnimController(other.transform.position);
            playerTrack = other.transform;
            if (PlayerDistance(playerTrack) < 1.1f && cooldownTimerAttack > coolDownAttack)
            {
                cooldownTimerAttack = 0;
                currentState = EnemyState.Attack;
            }
            else
            {
                currentState = EnemyState.Wait;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (currentState == EnemyState.IsDefeat) return;
        //if (inAttackAnim) return;
        if (other.GetComponent<Player>() != null)
        {
            currentState = EnemyState.ChasePlayer;
        }
    }

    private float PlayerDistance(Transform player)
    {
        return Vector2.Distance(transform.position, player.position);

    }


    public void ActiveAttackEnemyHunterCollider()
    {
        if (currentState == EnemyState.IsDefeat) return;
        if (Daggers.Count != 0)
        {
            ThrowKnife();
            currentState = EnemyState.ChasePlayer;
        }
        else
        {
            AttackCollider.enabled = true;
            AttackVisual.enabled = true;
            if (PlayerDistance(playerTrack) > 1.2)
            {
                currentState = EnemyState.ChasePlayer;
            }
            else
            {
                currentState = EnemyState.Wait;
            }
        }
    }

    private void ThrowKnife()
    {
        if (IsNgoRunning)
        {
            if (!IsOwner) return;
        
            EnemyShootServerRpc(playerTrack.position, transform.position);
            return;
        }
        
        
        GameObject knife = Instantiate(Daggers[0]);
        knife.GetComponent<ArrowProjectile>().SetDirection(playerTrack.position, transform.position);
        Daggers.RemoveAt(0);
    }

    private void Wait()
    {
        if (cooldownTimerAttack > coolDownAttack && !isAttacking)
        {
            cooldownTimerAttack = 0;
            currentState = EnemyState.Attack;
        }
    }
    
    private void isDefeat()
    {
        //CapsuleCollider2D capsuleCollider = GetComponent<CapsuleCollider2D>();
        if (capsuleCollider.enabled)
            capsuleCollider.enabled = false;
        if (agent.enabled)
        {
            agent.isStopped = true;
            agent.enabled = false; 
        }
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
    
    [ServerRpc]
    private void EnemyShootServerRpc(Vector3 tgt, Vector3 start, ServerRpcParams rpcParams = default)
    {
        var projectile = Daggers[0];
        if (projectile == null) return;
        
        var projNo = Instantiate(projectile.GetComponent<NetworkObject>(), start, Quaternion.identity);
        
        var proj = projNo.GetComponent<ArrowProjectile>();
        if (proj != null) proj.SetDirection(tgt, start);
        
        projNo.Spawn(true);
        Daggers.RemoveAt(0);
    }
}
