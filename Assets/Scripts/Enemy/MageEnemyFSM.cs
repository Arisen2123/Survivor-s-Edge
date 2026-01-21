using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using Unity.Netcode;
using UnityEngine.UIElements;

public class MageEnemyFSM : NetworkBehaviour
{
    public int expWorth;
    public EnemyState currentState;
    public EnemyState previousState;
    public NavMeshAgent agent;
    public Animator anim;
    public LayerMask playerLayer;
    public LayerMask WallsLayer;
    private Transform playerTrack;
    public float coolDownAttack;
    private float cooldownTimer = Mathf.Infinity;
    public float cooldownWaitPatrol;
    private float cooldownWaitPatrolTimer = Mathf.Infinity;
    //private bool canAttack = true;
    private float distance;
    private bool isAttacking = false;
    private int currentPoint = 0;
    public Vector3[] losowePunkty;
    public LayerMask groundLayer;
    private float cooldownTeleportTimer = Mathf.Infinity;
    public float cooldownTeleport;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    public NetworkVariable<NetworkObjectReference> TargetRef =
        new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    void Start()
    {
        losowePunkty = GetComponent<PatrolPoint>().GetPatrolPoints(5);
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        currentState = EnemyState.Patrol;

        if (IsNgoRunning)
        {
            TargetRef.OnValueChanged += OnTargetChanged;
            if (agent != null) agent.enabled = NetworkManager.Singleton.IsServer;
        }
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
    
    void Update()
    {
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
        }
        cooldownTimer += Time.deltaTime;
        cooldownWaitPatrolTimer += Time.deltaTime;
        cooldownTeleportTimer += Time.deltaTime;
    }
    public enum EnemyState
    {
        Patrol,
        Attack,
    }

    private void Patrol()
    { 
        if (PlayerInRange())
        {
            currentState = EnemyState.Attack;
        }

        if (previousState != EnemyState.Patrol)
        {
            cooldownWaitPatrolTimer = cooldownWaitPatrol/2;
            previousState = EnemyState.Patrol;
        }
        bool DestinationPatrolPoint = !agent.pathPending && agent.remainingDistance <= 0.2f;
        if (DestinationPatrolPoint)
        {
            anim.SetBool("StopIdle", false);
            if (cooldownWaitPatrolTimer >= cooldownWaitPatrol)
            {
                anim.SetBool("StopIdle", true);
                agent.SetDestination(losowePunkty[currentPoint % losowePunkty.Length]);
                EnemyAnimController(losowePunkty[currentPoint % losowePunkty.Length]);
                currentPoint ++;
                cooldownWaitPatrolTimer = 0;
            }
        }
        else
        {
            anim.SetBool("StopIdle", true);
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

    private void Attack()
    {
        if (PlayerInRange())
        {
            anim.SetBool("StopIdle", false);
            agent.ResetPath();
            if (!isAttacking && cooldownTimer > coolDownAttack)
            {
                //Debug.Log("Attack");
                isAttacking = true;
                cooldownTimer = 0;
                anim.SetBool("AttackEnd", false);
                AttackPos(playerTrack.position);
                anim.SetTrigger("AttackAnim");
            }
            Collider2D playerTooClose = Physics2D.OverlapCircle(transform.position, 2.5f, playerLayer);
            if (playerTooClose is not null  && cooldownTeleportTimer >= cooldownTeleport)
            {
                Vector2 tpPoint = teleportPoint();
                while (!Physics2D.OverlapPoint(tpPoint, groundLayer))
                {
                    tpPoint = teleportPoint();
                }
                transform.position = new Vector3(tpPoint.x, tpPoint.y, 0) + playerTrack.position;
                cooldownTeleportTimer = 0;
            }
        }
        else
        {
            currentState = EnemyState.Patrol;
            previousState = EnemyState.Attack;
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
    }
    
    private void AttackPos(Vector3 target)
    {
        Vector2 animAttack = (target - transform.position).normalized;
        if (math.abs(animAttack.x) > math.abs(animAttack.y))
        {
            anim.SetFloat("AttackVertical", 0);
            if (animAttack.x > 0)
            {
                anim.SetFloat("AttackHorizontal", 1);
            }
            else
            {
                anim.SetFloat("AttackHorizontal", -1);
            }
        }
        else
        {
            anim.SetFloat("AttackHorizontal", 0);
            if (animAttack.y > 0)
            {
                anim.SetFloat("AttackVertical", 1);
            }
            else
            {
                anim.SetFloat("VerticalMove", -1);
            }
        }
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

    private Vector2 teleportPoint()
    {
        float minRadius = 2.5f;
        float maxRadius = 4.5f;
        Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized;
        float randomDistance = Mathf.Sqrt(UnityEngine.Random.Range(minRadius * minRadius, maxRadius * maxRadius));
        return randomDir * randomDistance;
        
    }

    public Vector3 playerPosition => playerTrack != null ? playerTrack.position : transform.position;
    
    // public Vector3 playerPosition()
    // {
    //     if (playerTrack != null) return playerTrack.position;
    //     
    //     return transform.position;
    // }

    private void EnemyDisable()
    {
        Debug.Log("enemy dead");
        DespawnOrDestroy();
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, 5f);
        Gizmos.color = Color.darkBlue;
        Gizmos.DrawWireSphere(transform.position, 2.5f);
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
