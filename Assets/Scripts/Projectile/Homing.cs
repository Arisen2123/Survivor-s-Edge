using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Homing : MonoBehaviour
{
  public Transform target;
  public float speed;
  private Rigidbody2D rb;

  void Start()
  {
    target = GameObject.FindGameObjectWithTag("Enemy").transform;
    rb = GetComponent<Rigidbody2D>();
  }

  void FixedUpdate()
  {
    Vector2 direction = (Vector2)target.position - rb.position;
    direction.Normalize();
    
    float angleRadians = Mathf.Atan2(direction.y, direction.x);
    float angleDegrees = angleRadians * Mathf.Rad2Deg;
    transform.eulerAngles = new Vector3(0, 0, angleDegrees);
    
    float rotationAmount = Vector3.Cross(direction, rb.transform.up).z;
    rb.angularVelocity = -rotationAmount * speed;
    
    rb.linearVelocity = direction * speed;
  }
  
  private void OnCollisionEnter2D(Collision2D other)
  {
    gameObject.GetComponent<Animator>().SetTrigger("Hit");
    transform.position = other.contacts[0].point;
    Debug.Log("Trafienie przeciwnika");
  }

  public void DestroyMagicalProjectile()
  {
    Destroy(gameObject);
  }
}
