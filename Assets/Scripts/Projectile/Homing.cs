using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Homing : MonoBehaviour
{
  public Transform target;
  public float speed;
  private Rigidbody2D rb;
  private bool isMoving = true;

  void Start()
  {
    target = GameObject.FindGameObjectWithTag("Enemy").transform;
    rb = GetComponent<Rigidbody2D>();
  }

  void FixedUpdate()
  {
    if (isMoving)
    {
      Vector2 direction = (Vector2)target.position - rb.position;
      direction.y += 0.3f;
      direction.Normalize();
    
      float angleRadians = Mathf.Atan2(direction.y, direction.x);
      float angleDegrees = angleRadians * Mathf.Rad2Deg;
      transform.eulerAngles = new Vector3(0, 0, angleDegrees);
    
      float rotationAmount = Vector3.Cross(direction, rb.transform.up).z;
      rb.angularVelocity = -rotationAmount * speed;
    
      rb.linearVelocity = direction * speed;
    }
    else
    {
      Debug.Log("stopped");
      rb.angularVelocity = 0;
      rb.linearVelocity = Vector2.zero;
    }
  }
  
  private void OnCollisionEnter2D(Collision2D other)
  {
    gameObject.GetComponent<Animator>().SetTrigger("Hit");
    // transform.position = other.contacts[0].point;
    
    isMoving = false;
    Debug.Log("Trafienie przeciwnika");
  }

  public void DestroyMagicalProjectile()
  {
    Destroy(gameObject);
  }
}
