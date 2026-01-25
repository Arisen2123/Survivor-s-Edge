using Unity.Netcode;
using UnityEngine;

public class EnemyProjectiles : MonoBehaviour
{
    public float speed = 2f;
    private Vector3 target;
    private Vector3 start;
    private CapsuleCollider2D boxCollider;
    public Vector3 direction;

    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
    
    void Update()
    {
        //transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.position += direction * speed * Time.deltaTime;
        if (direction == Vector3.zero) DespawnOrDestroy();
    }

    public void SetDirection(Vector3 _target, Vector3 _start)
    {
        target = _target;
        transform.position = _start;
        direction = target - transform.position;
        float angleRadians = Mathf.Atan2(direction.y, direction.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angleDegrees);
        direction = direction.normalized;
        gameObject.SetActive(true);
        boxCollider.enabled = true;
    }
    
    private void DespawnOrDestroy()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening) gameObject.GetComponent<NetDispawnOnHit>().Despawn();
        else
        {
            Destroy(gameObject);
        }
    }
}
