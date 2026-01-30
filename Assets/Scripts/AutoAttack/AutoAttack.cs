using System.Linq;
using UnityEngine;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.VisualScripting;

public class AutoAttack : NetworkBehaviour
{
    [SerializeField] private Transform EnemyPointer;
    private Vector3 target;
    public float attackRange = 1.5f;
    private Transform enemyTarget;
    public LayerMask enemyLayer;
    public Animator anim;
    private NetworkAnimator networkAnimator;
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
        
        anim = GetComponent<Animator>();
        
        networkAnimator = GetComponent<NetworkAnimator>();
        
    }
    
    void Update()
    {
        var respawn = GetComponent<NetworkPlayerRespawn>();
        if (respawn != null && !respawn.IsAlive.Value) return;
        
        if (IsNgoRunning && !IsOwner)
            return;
        Vector3 origin = IsNgoRunning
            ? NetworkManager.Singleton.LocalClient.PlayerObject.transform.position
            : transform.position;
        
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(origin, attackRange, enemyLayer);
        if (enemiesInRange.Length == 0 || enemiesInRange.All(enemys => enemys.isTrigger)) 
            return;
        
        minDistance = Vector2.Distance(origin, enemiesInRange[0].GetComponent<Rigidbody2D>().position);
        foreach (Collider2D enemy in enemiesInRange)
        {
            if (enemy.isTrigger) continue;
            
            float newMinDistance = Vector2.Distance(origin, enemy.GetComponent<Rigidbody2D>().position);
            if (minDistance >= Vector2.Distance(origin, enemy.GetComponent<Rigidbody2D>().position))
            {
                minDistance = newMinDistance;
                target = enemy.GetComponent<Rigidbody2D>().position;
            }
        }
        
        ProjectileControl.target = target;
        
        Debug.Log($"After SetBool: {anim.GetBool("isAttack")}  anim:{anim.GetInstanceID()} go:{anim.gameObject.name}");
        
        if (anim.GetBool("isAttack") == false && anim.GetBool("isMoving") == false && cooldownTimer > coolDownAttack)
        {
            if (HasLineOfSight(origin, target)) AttackPos(target);
        }
        
        cooldownTimer += Time.deltaTime;
    }
    
    private void AttackPos(Vector3 target)
    {
        Vector3 origin = IsNgoRunning
            ? NetworkManager.Singleton.LocalClient.PlayerObject.transform.position
            : transform.position;
        
        Vector2 animAttack = (target - origin).normalized;

        if (math.abs(animAttack.x) > math.abs(animAttack.y))
        {
            anim.SetBool("isAttack", true);
            
            if (IsNgoRunning)  networkAnimator.SetTrigger("AttackSide");
            else anim.SetTrigger("AttackSide");
            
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
                if (IsNgoRunning) networkAnimator.SetTrigger("AttackUp");
                else anim.SetTrigger("AttackUp");
            }
            if (animAttack.y < 0)
            {
                if (IsNgoRunning) networkAnimator.SetTrigger("AttackDown");
                else anim.SetTrigger("AttackDown");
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
