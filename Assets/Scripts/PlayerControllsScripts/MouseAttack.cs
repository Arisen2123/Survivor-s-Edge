using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class MouseAttack : MonoBehaviour
{
    [SerializeField] private Transform ArrowPointer;
    [SerializeField] private GameObject[] arrows;
    private Vector3 target;
    public float attackRange = 1.5f;
    private Transform enemyTarget;
    public LayerMask enemyLayer;
    
    public Animator anim;
    void Start()
    {
        
    }
    
    void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && anim.GetBool("isMoving") == false)
        {
            Vector3 mousePosition = Mouse.current.position.ReadValue();
            mousePosition.z = 10f;
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            worldPosition.z = 0f;
            
            Collider2D hit = Physics2D.OverlapPoint(worldPosition, enemyLayer);
            if (hit != null)
            {
                Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

                foreach (Collider2D enemy in enemiesInRange)
                {
                    if (enemy.gameObject == hit.gameObject)
                    {
                        Attack(worldPosition);
                        break;
                    }
                }
            }
        }
    }
    
    private void Attack(Vector3 target)
    {
        Vector2 animAttack = (target - transform.position).normalized;
        ArrowPointer.transform.position = new Vector3(target.x, target.y, 0);
        if (math.abs(animAttack.x) > math.abs(animAttack.y))
        {
            anim.SetBool("isAttack", true);
            anim.SetTrigger("AttackSide");
            //Debug.Log(animAttack.x < 0);
            if (animAttack.x < 0)
                transform.localScale = new Vector3(1, 1, 1);
            else
            {
                Debug.Log("jest w else");
                transform.localScale = new Vector3(-1, 1, 1);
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
        arrows[BaseArrow()].GetComponent<ArrowProjectile>().SetDirection(target, transform.position);
        Debug.Log("Attack ");
    }
    public void AttackEnd()
    {
        //Debug.Log("koniec ataku");
        anim.SetBool("isAttack", false);
        anim.ResetTrigger("AttackDown");
        anim.ResetTrigger("AttackUp");
        anim.ResetTrigger("AttackSide");
    }

    private int BaseArrow()
    {
        for (int i = 0; i < arrows.Length; i++)
        {
            if (!arrows[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    
}

