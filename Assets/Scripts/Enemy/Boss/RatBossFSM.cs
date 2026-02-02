using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;

public class RatBossFSM : NetworkBehaviour
{
    public int expWorth;
    public EnemyState currentState;
    public NavMeshAgent agent;
    public Animator anim;
    
    public Vector3[] losowePunkty;
    public LayerMask playerLayer;
    public LayerMask WallsLayer;
    private int currentPoint = 0;
    private CapsuleCollider2D capsuleCollider;
    public Transform playerTrack;
    public float defenceCooldown;
    private bool canAttack = true;
    private bool PoisonCircleIsActive = false;
    public GameObject PoisonCircle;
    private List<GameObject> activeCircles= new List<GameObject>();
    //public float meleeEnemyMovementSpeed = 1.8f;
    public int dashCount = 0;
    private bool isMovingToDash = false;
    private Coroutine spawnCircle;
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    public NetworkVariable<NetworkObjectReference> TargetRef =
        new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    private void GenPatrol()
    {
        losowePunkty = GetComponent<PatrolPoint>().GetPatrolPoints(6);
    }
    void Start()
    {
        GenPatrol();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        currentState = EnemyState.Defence;
        //agent.speed = meleeEnemyMovementSpeed;
    }

    private IEnumerator SpawnCircle()
    {
        if (PoisonCircle == null) yield break;
        for (int i = 0; i < 3; i++)
        {
            GameObject PoisonCirleInstance = Instantiate(PoisonCircle, transform.position, Quaternion.identity);
            PoisonCirleInstance.gameObject.GetComponent<PoisonCircle>().centerPoint = transform;
            activeCircles.Add(PoisonCirleInstance);
            yield return new WaitForSeconds(2f);
        }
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
            case EnemyState.Defence:
                Defence();
                break;
            case EnemyState.Attack:
                Attack();
                break;
        }
    }
    
    IEnumerator DefenceCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(defenceCooldown);
        canAttack = true;
    }
    
    public enum EnemyState
    {
        Attack,
        Defence
    }
    private void Attack()
    {
        if (isMovingToDash && !agent.pathPending && agent.remainingDistance <= 0.5f)
        {
            isMovingToDash = false;
            dashCount++;
        }
        
        if (!isMovingToDash && dashCount < 3)
        {
            Vector3 targetPos = playerTrack.position;
            agent.SetDestination(targetPos);
            EnemyAnimController(targetPos);
        
            isMovingToDash = true;
        }
        
        if (dashCount >= 3 || playerTrack == null)
        {
            dashCount = 0;
            isMovingToDash = false;
            agent.ResetPath();
            currentState = EnemyState.Defence;
            canAttack = false;
            anim.SetBool("IsAttackAnim", false);
            StartCoroutine(DefenceCooldown());
        }
    }

    private void Defence()
    {
        if (!PoisonCircleIsActive)
        {
            PoisonCircleIsActive = true;
            spawnCircle = StartCoroutine(SpawnCircle());
        }
        
        if (PlayerInRange() && canAttack)
        {
            ExitDefenceState();
            currentState = EnemyState.Attack;
            anim.SetBool("IsAttackAnim", true);
        }
    }
    private void ExitDefenceState()
    {
        if (spawnCircle != null) StopCoroutine(spawnCircle);
    
        foreach (GameObject circle in activeCircles)
        {
            if (circle != null) Destroy(circle);
        }
        activeCircles.Clear();
        PoisonCircleIsActive = false;
    }

    private bool PlayerInRange()
    {
        Collider2D player = Physics2D.OverlapCircle(transform.position, 10f, playerLayer);
        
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
        if (distance <= 10f)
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
            capsuleCollider.direction = CapsuleDirection2D.Horizontal;
            capsuleCollider.size = new Vector2(2f, 1.5f);
            anim.SetFloat("VerticalMove", 0);
            if (animMovement.x > 0)
            {
                anim.SetFloat("HorizontalMove", 1);
                capsuleCollider.offset = new Vector2(0.4f,0);
            }
            else
            {
                anim.SetFloat("HorizontalMove", -1);
                capsuleCollider.offset = new Vector2(-0.4f,0);
            }
        }
        else
        {
            capsuleCollider.direction = CapsuleDirection2D.Vertical;
            capsuleCollider.size = new Vector2(1.5f, 2f);
            anim.SetFloat("HorizontalMove", 0);
            if (animMovement.y > 0)
            {
                capsuleCollider.offset = new Vector2(0, 0.4f);
                anim.SetFloat("VerticalMove", 1);
            }
            else
            {
                capsuleCollider.offset = new Vector2(0, -0.4f);
                anim.SetFloat("VerticalMove", -1);
            }
        }
    }

    private void OnDisable()
    {
        ExitDefenceState();
    }
}
