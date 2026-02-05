using Unity.Netcode;
using UnityEngine;

public class MagicalProjectile : MonoBehaviour
{
    public float speed = 2f;
    
    public Vector3 target;
    public Vector3 start;
    private CapsuleCollider2D boxCollider;
    [HideInInspector] public Vector3 direction;

    public bool moving = true;

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
    
    void Update()
    {
        if (moving) transform.position += direction * speed * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        boxCollider.enabled = false;
        gameObject.GetComponent<Animator>().SetTrigger("Hit");
        transform.position = other.contacts[0].point;
        moving = false;
        //Debug.Log("Trafienie przeciwnika");
    }

    public void DestroyMagicalProjectile()
    {
        if (!IsNgoRunning)
        {
            moving = true;
            gameObject.SetActive(false);
            boxCollider.enabled = false;
            return;
        }
        
        DespawnOrDestroy();
    }

    public void SetDirection(Vector3 _target, Vector3 _start)
    {
        target = _target;
        transform.position = _start;
        direction = target - transform.position;
        float angleRadians = Mathf.Atan2(direction.y, direction.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angleDegrees);
        if (!IsNgoRunning)
        {
            gameObject.SetActive(true);
            boxCollider.enabled = true;
        }
        direction = direction.normalized;
    }
    
    private void DespawnOrDestroy()
    {
        if (IsNgoRunning) gameObject.GetComponent<NetDispawnOnHit>().Despawn();
        else
        {
            gameObject.SetActive(false);
            if (boxCollider != null) boxCollider.enabled = false;   
        }
    }
}
