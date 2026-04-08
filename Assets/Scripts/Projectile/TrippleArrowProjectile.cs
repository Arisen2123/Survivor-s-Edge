using UnityEngine;

public class TrippleArrowProjectile : MonoBehaviour
{
    public float speed = 2f;
    private Vector3 direction;
    private CapsuleCollider2D boxCollider;
    
    //public GameObject MidArrow;
    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    public void ThisArrowActive(Vector3 _direction, GameObject MidArrow, float angleRadiansProjectile)
    {
        float ProjectileAngle = angleRadiansProjectile * Mathf.Deg2Rad;
        transform.position = MidArrow.transform.position;
        direction = _direction;
        direction = new Vector3((direction.x * Mathf.Cos(ProjectileAngle) - direction.y * Mathf.Sin(ProjectileAngle)),
            direction.x * Mathf.Sin(ProjectileAngle) + direction.y * Mathf.Cos(ProjectileAngle), 0f);
        float angleRadians = Mathf.Atan2(direction.y, direction.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angleDegrees - 90f);
        direction = direction.normalized;
        gameObject.SetActive(true);
        boxCollider.enabled = true;
    }
}
