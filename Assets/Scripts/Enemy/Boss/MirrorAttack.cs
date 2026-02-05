using Unity.Netcode;
using UnityEngine;
public class MirrorAttack : NetworkBehaviour
{
    private CircleCollider2D circleCollider;
    
    [SerializeField] private NetworkObject enemyBoltPrefab;
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    void Start()
    {
        circleCollider = GetComponent<CircleCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Vector3 target;
        ContactPoint2D contact = other.contacts[0];
        if (other.gameObject.GetComponent<ArrowProjectile>() != null)
        {
            Vector3 reverseDirection = -(other.gameObject.GetComponent<ArrowProjectile>().direction);
            target = contact.point + (Vector2)reverseDirection * 10f; 
        }
        else if (other.gameObject.GetComponent<MagicalProjectile>() != null)
        {
            Vector3 reverseDirection = -(other.gameObject.GetComponent<MagicalProjectile>().direction);
            target = contact.point + (Vector2)reverseDirection * 10f; 
        }
        else
        {
            Vector2 incomingDirection = (contact.point - (Vector2)other.transform.position).normalized;
            target = (Vector2)transform.position -incomingDirection * 10f;   
        }
        
        if (!IsNgoRunning)
        {
            GameObject poisonBolt = PoisonboltPool.poisonBoltHolder.GetPoisonbolt();
            if (poisonBolt is null) return;
            poisonBolt.GetComponent<EnemyProjectiles>().SetDirection(target, transform.position);
            return;
        }
        if (!IsOwner) return;
        
        EnemyShootServerRpc(target, transform.position);
    }
    [ServerRpc]
    private void EnemyShootServerRpc(Vector3 tgt, Vector3 start, ServerRpcParams rpcParams = default)
    {
        if (enemyBoltPrefab == null) return;
        
        var projNo = Instantiate(enemyBoltPrefab, start, Quaternion.identity);
        
        var proj = projNo.GetComponent<EnemyProjectiles>();
        if (proj != null) proj.SetDirection(tgt, start);
        
        projNo.Spawn(true);
    }
}
