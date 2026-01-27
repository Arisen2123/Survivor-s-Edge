using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class BalistaManager : NetworkBehaviour
{
    public Animator anim;
    public Vector2 direction;
    public float range;
    [SerializeField] private LayerMask playerLayer;
    
    [SerializeField] private NetworkObject enemyArrowPrefab;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    public void Update()
    {
        RaycastHit2D hitPlayer = Physics2D.Raycast(transform.position, direction, range, playerLayer);
        if (hitPlayer.collider is not null && anim.GetBool("isAttack") == false)
        {
            BalistaStartAttackAnim();
        }
    }

    public void SetBalistaDirection(Vector2 dir)
    {
        direction = dir;
    }

    private void BalistaStartAttackAnim()
    {
        anim.SetBool("isAttack", true);
        anim.SetTrigger("Attack");
    }
    
    public void BalistaEndAttackAnim()
    {
        anim.SetBool("isAttack", false);
        anim.ResetTrigger("Attack");
    }

    public void BalistaAttack()
    {
        Vector3 target = transform.position + (Vector3)direction;

        if (!IsNgoRunning)
        {
            GameObject arrow = PoisonArrowPool.PoisonArrowHolder.GetPoisonArrow();
            if (arrow is null) return;
        
            arrow.GetComponent<ArrowProjectile>().SetDirection(target, transform.position);
            return;
        }

        if (!IsOwner) return;
        
        EnemyShootServerRpc(target, transform.position);
    }
    
    [ServerRpc]
    private void EnemyShootServerRpc(Vector3 tgt, Vector3 start, ServerRpcParams rpcParams = default)
    {
        if (enemyArrowPrefab == null) return;
        
        var projNo = Instantiate(enemyArrowPrefab, start, Quaternion.identity);
        
        var proj = projNo.GetComponent<ArrowProjectile>();
        if (proj != null) proj.SetDirection(tgt, start);
        
        projNo.Spawn(true);
    }
}
