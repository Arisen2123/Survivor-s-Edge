using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    public float speed = 2f;
    public Transform Lewo;
    public Transform Prawo;
    private Vector3 target;
    private Vector3 start;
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

    public void SetDirection(Vector3 _target, Vector3 _start)
    {
        target = _target;
        transform.position = _start;
        direction = target - transform.position;
        //Prawo.position = Vec(_target, _start, -30f);
        float angleRadians = Mathf.Atan2(direction.y, direction.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angleDegrees - 90f);
        gameObject.SetActive(true);
        boxCollider.enabled = true;
        direction = direction.normalized;
        angleRadians = 45f * Mathf.Deg2Rad;
        float angleRadians2 = -45f * Mathf.Deg2Rad;
        Prawo.position = new Vector3((direction.x * Mathf.Cos(angleRadians) - direction.y * Mathf.Sin(angleRadians)),
            direction.x * Mathf.Sin(angleRadians) + direction.y * Mathf.Cos(angleRadians), 0f);
        Lewo.position = new Vector3((direction.x * Mathf.Cos(angleRadians2) - direction.y * Mathf.Sin(angleRadians2)),
            direction.x * Mathf.Sin(angleRadians2) + direction.y * Mathf.Cos(angleRadians2), 0f);
    }
    
}
