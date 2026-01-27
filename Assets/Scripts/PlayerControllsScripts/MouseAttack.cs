using Unity.Mathematics;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class MouseAttack : MonoBehaviour
{
    [SerializeField] private Transform EnemyPointer;
    private Vector3 target;
    public float attackRange;
    private Transform enemyTarget;
    public LayerMask enemyLayer;
    public LayerMask wallLayer;
    public Animator anim;
    public float coolDownAttack;
    private float cooldownTimer = Mathf.Infinity;
    private SpriteRenderer SR;
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    void Start()
    {
        SR = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        if (IsNgoRunning)
        {
            // var no = GetComponent<NetworkObject>();
            // if (no != null && !no.IsOwner)
            // {
            //     return;
            // }
            
            var po = NetworkManager.Singleton?.LocalClient?.PlayerObject;
            if (po == null) return;

            if (po.gameObject != gameObject) return;
        }
        
        if (Mouse.current.rightButton.wasPressedThisFrame && anim.GetBool("isMoving") == false && cooldownTimer > coolDownAttack)
        {
            
            Vector3 mousePosition = Mouse.current.position.ReadValue();
            mousePosition.z = 10f;
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            worldPosition.z = 0f;
            
            Vector3 origin = IsNgoRunning
                ? NetworkManager.Singleton.LocalClient.PlayerObject.transform.position
                : transform.position;
            
            Collider2D[] hits = Physics2D.OverlapPointAll(worldPosition, enemyLayer);

            foreach (Collider2D hit in hits)
            {
                if (hit != null && hit.isTrigger == false)
                {
                    float distance = Vector2.Distance(origin, hit.GetComponent<Rigidbody2D>().position);
                    
                    // Debug.Log($"Distance {distance} origin={origin} myTransform={transform.position} enemyTransform={hit.GetComponent<Rigidbody2D>().position}");
                    if (distance <= attackRange  && HasLineOfSight(origin, worldPosition))
                    {
                        Attack(worldPosition);
                        ProjectileControl.target = worldPosition;
                    }
                }
            }
        }
        cooldownTimer += Time.deltaTime;
    }
    
    private void Attack(Vector3 target)
    {
        Vector2 animAttack = (target - transform.position).normalized;
        
        if (math.abs(animAttack.x) > math.abs(animAttack.y))
        {
            anim.SetBool("isAttack", true);
            anim.SetTrigger("AttackSide");
            if (!IsNgoRunning)
            {
                if (animAttack.x < 0)
                    SR.flipX = false;
                else
                {
                    SR.flipX = true;
                }
            }
        }
        else
        {
            anim.SetBool("isAttack", true);
            if (animAttack.y > 0)
            {
                Debug.Log($"animAttack: {animAttack.y}");
                anim.SetTrigger("AttackUp");
            }
            if (animAttack.y < 0)
            {
                Debug.Log($"animAttack: {animAttack.y}");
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

