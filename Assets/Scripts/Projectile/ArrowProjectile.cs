using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    public float speed = 2f;
    
    public Vector3 target;
    public Vector3 start;
    private CapsuleCollider2D boxCollider;
    private Vector3 direction;

    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
    
    void Update()
    {
        //transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        gameObject.GetComponent<Animator>().SetTrigger("Hit");
        // gameObject.SetActive(false);
        // boxCollider.enabled = false;
        Debug.Log("Trafienie przeciwnika");
    }

    public void SetDirection(Vector3 _target, Vector3 _start)
    {
        target = _target;
        transform.position = _start;
        direction = target - transform.position;
        float angleRadians = Mathf.Atan2(direction.y, direction.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angleDegrees);
        gameObject.SetActive(true);
        boxCollider.enabled = true;
        direction = direction.normalized;
    }
}
