using UnityEngine;

public class ArrowProjectile : MonoBehaviour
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
    }

    public void SetDirection(Vector3 _target, Vector3 _start)
    {
        target = _target;
        transform.position = _start;
        direction = target - transform.position;
        //Prawo.position = Vec(_target, _start, -30f);
        float angleRadians = Mathf.Atan2(direction.y, direction.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angleDegrees - 90f);
        direction = direction.normalized;
        gameObject.SetActive(true);
        boxCollider.enabled = true;
        //direction = direction.normalized;
    }
    
}
