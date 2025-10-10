using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMouseControll : MonoBehaviour
{
    private Vector3 target;
    public float attackRange = 1.5f;
    public NavMeshAgent player;
    private Transform enemyTarget;
    public LayerMask enemyLayer;

    private void Awake()
    {
        //player = GetComponent<NavMeshAgent>();
        player.updateRotation = false;
        player.updateUpAxis = false;
    }

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector3 mousePosition = Mouse.current.position.ReadValue();
            mousePosition.z = 10f; 
            target = Camera.main.ScreenToWorldPoint(mousePosition);
            target.z = 0f;
            
            RaycastHit2D[] hits = Physics2D.RaycastAll(target, Vector2.zero);
            
            if (hits.Length == 1 && LayerMask.LayerToName(hits[0].collider.gameObject.layer)== "ground")
            {
                //Debug.Log("Kliknięto w: " + hi.collider.name + " | Layer: " + LayerMask.LayerToName(hi.collider.gameObject.layer));
                player.SetDestination(target);
            }
            
            if (LayerMask.LayerToName(hits[0].collider.gameObject.layer)== "enemy")
            {
                Collider2D enemy = Physics2D.OverlapCircle(transform.position, attackRange, enemyLayer);
                if (enemy != null && enemy.name == hits[0].collider.gameObject.name)
                {
                    Attack();
                }
                else
                {
                    enemyTarget = hits[0].collider.transform;
                    Vector2 direction = (enemyTarget.position - transform.position).normalized;
                    Vector2 stopPosition = (Vector2)enemyTarget.position - direction * attackRange;
                    player.SetDestination(stopPosition);
                }
            }
        }
    }

    private void Attack()
    {
        Debug.Log("Attack ");
    }
    public Vector3 GetTargetPosition()
    {
        return target;
    }
}

