using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Homing : MonoBehaviour
{
  [Header("Refs")]
  private Rigidbody2D rb;
  public LayerMask enemyLayer;
  [SerializeField] private Ability ability;
  
  [Header("Homing")]
  public float speed = 5f;
  public float turnGain = 3f;
  public float detectionRange = 8f;
  public float searchInterval = 0.1f;
  private bool isMoving = true;
  
  public Transform target;
  private float nextSearch;

  void Start()
  {
    AcquireTarget();
    if (target == null)
    {
      Destroy(gameObject);
      ability.state = Ability.AbilityState.ready;
      ability.currentCooldownTime = 0;
    }
    else
    {
      gameObject.SetActive(true);
    }
  }

  void FixedUpdate()
  {
    if (Time.fixedTime >= nextSearch || target == null)
    {
      nextSearch = Time.fixedTime + searchInterval;
      AcquireTarget();
    }

    if (target == null)
    {
      Destroy(gameObject);
      return;
    }
    
    if (isMoving)
    {
      Vector2 direction = (Vector2)target.position - rb.position;
      direction.y += 0.3f;
      direction.Normalize();
    
      float angleRadians = Mathf.Atan2(direction.y, direction.x);
      float angleDegrees = angleRadians * Mathf.Rad2Deg;
      transform.eulerAngles = new Vector3(0, 0, angleDegrees);
    
      float rotationAmount = Vector3.Cross(direction, rb.transform.up).z;
      rb.angularVelocity = -rotationAmount * turnGain;
    
      rb.linearVelocity = direction * speed;
    }
    else
    {
      rb.angularVelocity = 0;
      rb.linearVelocity = Vector2.zero;
    }
  }

  public void AcquireTarget()
  {
    // rb = gameObject.GetComponent<Rigidbody2D>();
    //
    // Collider2D[] targets = Physics2D.OverlapCircleAll(rb.position, detectionRange, enemyLayer);
    // Transform closestTarget = null;
    // float closestDistance = float.MaxValue;
    //
    // for (int i = 0; i < targets.Length; i++)
    // {
    //   Transform target = targets[i].transform;
    //   if (target == transform) continue;
    //   float sqr = ((Vector2)target.position - rb.position).sqrMagnitude;
    //   if (sqr < closestDistance)
    //   {
    //     closestDistance = sqr;
    //     closestTarget = target;
    //   }
    // }
    // target = closestTarget;
    
    rb =  GetComponent<Rigidbody2D>();

    if (HomingTargeting.TryGetClosestTarget(rb.position, detectionRange, enemyLayer, transform, out var t))
    {
      target = t;
    }
    else
    {
      target = null;
    }
  }

  public bool CheckTarget()
  {
    if (target == null) return false;
    return true;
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
