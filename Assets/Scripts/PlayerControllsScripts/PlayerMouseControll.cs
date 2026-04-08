using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Unity.Mathematics;

public class PlayerMouseControll : MonoBehaviour
{
    private Vector3 target;
    [HideInInspector] public NavMeshAgent player;
    public Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer SR;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask enemyLayer;
    
    public Movement.State MoveState;
    [HideInInspector] public float dashSpeedDrop;
    [HideInInspector] public float dashSpeed;
    [HideInInspector] public float minimumDashSpeed;
    
    private Vector2 currentDashDir;

    private void Awake()
    {
        //player = GetComponent<NavMeshAgent>();
        // anim = GetComponent<Animator>();
        player = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody2D>();
        player.updateRotation = false;
        player.updateUpAxis = false;
        player.updatePosition = false;
        SR = GetComponent<SpriteRenderer>();
    }
    
    private void Start()
    {
        anim.runtimeAnimatorController = anim.runtimeAnimatorController;
        MoveState = Movement.State.Normal;
    }

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && MoveState == Movement.State.Normal)
        {
            Vector3 mousePosition = Mouse.current.position.ReadValue();
            mousePosition.z = 10f;
            target = Camera.main.ScreenToWorldPoint(mousePosition);
            target.z = 0f;
            Collider2D[] enemyHits = Physics2D.OverlapPointAll(target, enemyLayer);
            foreach (var enemyHit in enemyHits)
            {
                if (!enemyHit.isTrigger) return;
            }
            Collider2D[] hits = Physics2D.OverlapPointAll(target, groundLayer);
            foreach (Collider2D hit in hits)
            {
                if (hit != null && hit.isTrigger)
                {
                    AnimationCon(target);
                    player.ResetPath();
                    player.velocity = Vector3.zero;
                    rb.linearVelocity = Vector3.zero;
                    player.SetDestination(target);
                    return;
                }
            }
        }
        if (MoveState == Movement.State.Dashing)
        {
            dashSpeed -= dashSpeed * dashSpeedDrop * Time.deltaTime;
            if (dashSpeed < minimumDashSpeed)
            {
                MoveState = Movement.State.Normal;
                rb.linearVelocity = Vector2.zero;
                player.nextPosition = transform.position; 
            }
        }
        bool isMoving = player.velocity.magnitude > 0.05f;
        anim.SetBool("isMoving", isMoving);
        //anim.SetBool("isMoving", !(Vector3.Distance(transform.position, lastPosition) < 0.01f));
    }

    public void StartDash()
    {
        if (anim.GetBool("isMoving"))
        {
            MoveState = Movement.State.Dashing;
            Debug.Log("dash");
            currentDashDir = (GetTargetPosition() - transform.position).normalized;
            player.ResetPath();
        }
        else
        {
            MoveState = Movement.State.Normal;
        }
    }

    private void FixedUpdate()
    {
        if (player.hasPath && MoveState == Movement.State.Normal)
        {
            Vector3 next = player.nextPosition;
            Vector2 newPos = Vector2.MoveTowards(rb.position, next, player.speed );
            rb.MovePosition(newPos);
        }
        else if (MoveState == Movement.State.Dashing)
        {
            rb.linearVelocity = currentDashDir * dashSpeed;
        }

    }
    
    public Vector3 GetTargetPosition()
    {
        return target;
    }
    private void AnimationCon(Vector3 target)
    {
        //Debug.Log("Anim Con hello");
        SR.flipX = false;
        Vector2 animMovement = (target - transform.position).normalized;
        if (math.abs(animMovement.x) > math.abs(animMovement.y))
        {
            anim.SetFloat("moveX", math.abs(animMovement.x));
            if (animMovement.x > 0)
                //transform.localScale = new Vector3(-1, 1, 1);
                SR.flipX = true;
            else
                //transform.localScale = new Vector3(1, 1, 1);
                SR.flipX = false;
            anim.SetFloat("moveY", 0f);
        }
        else
        {
            anim.SetFloat("moveY", animMovement.y);
            anim.SetFloat("moveX", 0f);
        }
    }
}

