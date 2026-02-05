using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Homing : NetworkBehaviour
{
  [Header("Refs")]
  private Rigidbody2D rb;
  private Animator anim;
  [SerializeField] private float hitDistance = 0.25f;
  public LayerMask enemyLayer;
  [SerializeField] private Ability ability;
  
  [Header("Homing")]
  public float speed = 5f;
  public float turnGain = 3f;
  public float detectionRange = 8f;
  public float searchInterval = 0.1f;
  
  public Transform target;
  private float nextSearch;

  private bool snapToTargetOnce;
  
  private bool hitTriggered;

  private readonly NetworkVariable<ulong> TargetNetId = new(0, NetworkVariableReadPermission.Everyone,
    NetworkVariableWritePermission.Server);
  
  private ulong pendingTargetNetId;
  
  private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
  private bool ShouldSimulate => !IsNgoRunning || IsServer;

  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
    anim = gameObject.GetComponent<Animator>();
  }

  public override void OnNetworkSpawn()
  {
    nextSearch = 0f;

    TargetNetId.OnValueChanged += OnTargetNetIdChanged;

    OnTargetNetIdChanged(0, TargetNetId.Value);

    if (ShouldSimulate)
    {
      AcquireTargetServer();
    }
  }

  public override void OnNetworkDespawn()
  {
    TargetNetId.OnValueChanged -= OnTargetNetIdChanged;
  }
  
  void Start()
  {
    if (NetworkManager.Singleton != null || NetworkManager.Singleton.IsListening) return;
    
    AcquireTargetSingleplayer();
    
    if (target == null)
    {
      Destroy(gameObject);
    }
  }

  void FixedUpdate()
  {
    if (Time.fixedTime >= nextSearch || target == null)
    {
      nextSearch = Time.fixedTime + searchInterval;
      if (IsNgoRunning) AcquireTargetServer();
      else AcquireTargetSingleplayer();
    }
    
    if (!ShouldSimulate)
    {
      if (IsNgoRunning)
      {
        UpdateVisualRotationOnly();
        return;
      }
    }
    
    if (hitTriggered) return;

    if (target == null)
    {
      // DespawnOrDestroy();
      return;
    }
    
    float sqr = (target.transform.position - transform.position).sqrMagnitude;
    if (sqr <= hitDistance * hitDistance)
    {
      TriggerHit();
      return;
    }
    
    Vector2 direction = (Vector2)target.position - rb.position;
    direction.y += 0.4f;
    direction.Normalize();
    
    float angleRadians = Mathf.Atan2(direction.y, direction.x);
    float angleDegrees = angleRadians * Mathf.Rad2Deg;
    transform.eulerAngles = new Vector3(0, 0, angleDegrees);
    
    float rotationAmount = Vector3.Cross(direction, rb.transform.up).z;
    rb.angularVelocity = -rotationAmount * turnGain;
    rb.linearVelocity = direction * speed;
  }

  

  private void OnCollisionEnter2D(Collision2D other)
  {
    rb.simulated = false;
    anim.SetTrigger("Hit");
    
    Debug.Log("Trafienie przeciwnika");
  }
  
  // -------------------- Target Acquisition --------------------
  
  public void AcquireTargetSingleplayer()
  {
    if (rb == null) rb = GetComponent<Rigidbody2D>();
    

    if (HomingTargeting.TryGetClosestTarget(transform.position, detectionRange, enemyLayer, transform, out var t))
    {
      target = t;
    }
    else
    {
      target = null;
    }
  }

  private void AcquireTargetServer()
  {
    if (!IsServer) return;

    Collider2D[] hits = Physics2D.OverlapCircleAll(rb.position, detectionRange, enemyLayer);

    NetworkObject closestNo = null;
    float best = float.MaxValue;

    foreach (var hit in hits)
    {
      if (hit == null) continue;
      
      var no = hit.GetComponent<NetworkObject>();
      if (no == null || !no.IsSpawned) continue;
      
      float sqr = ((Vector2)no.transform.position - rb.position).sqrMagnitude;
      if (sqr < best)
      {
        best = sqr;
        closestNo = no;
      }
    }

    TargetNetId.Value = closestNo != null ? closestNo.NetworkObjectId : 0;
    target = closestNo != null ? closestNo.transform : null;
    // TargetNet.Value = target;
    Debug.Log("Target: " + closestNo);
  }
  
  // -------------------- Helpers --------------------

  private void OnTargetNetIdChanged(ulong oldNetId, ulong netId)
  {
    if (!IsNgoRunning) return;

    if (netId == 0)
    {
      pendingTargetNetId = netId;
      target = null;
      snapToTargetOnce = false;
      return;
    }
    
    pendingTargetNetId = netId;

    TryResolveTarget(pendingTargetNetId);
  }
  
  private void TryResolveTarget(ulong targetNetId)
  {
    if (NetworkManager.Singleton == null) return;

    if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(targetNetId, out NetworkObject no) &&
        no != null)
    {
      target = no.transform;

      if (!IsServer && !snapToTargetOnce && rb != null && target != null)
      {
        SnapRotationToTarget();
        snapToTargetOnce = true;
      }
    }
  }
  
  private void SnapRotationToTarget()
  {
    Vector2 dir = (Vector2)target.position - rb.position;
    dir.y += 0.4f;
    if (dir.sqrMagnitude < 0.0001f) return;
    
    float angle = Mathf.Atan2(dir.y, dir.x);
    transform.eulerAngles = new Vector3(0, 0, angle);
  }
  
  private void UpdateVisualRotationOnly()
  {
    
    if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(TargetNetId.Value, out var no))
      target = no.transform;
    
    if (target == null || rb == null) return;
    
    Vector2 direction = (Vector2)target.position - rb.position;
    direction.y += 0.4f;

    if (direction.magnitude < 0.0001f) return;
    
    float angleRadians = Mathf.Atan2(direction.y, direction.x);
    float angleDegrees = angleRadians * Mathf.Rad2Deg;
    transform.eulerAngles = new Vector3(0, 0, angleDegrees);
  }

  private void TriggerHit()
  {
    hitTriggered = true;
    
    if (rb == null) return;
    
    rb.linearVelocity = Vector2.zero;
    rb.angularVelocity = 0;
    
    if (anim == null) return;
    
    anim.SetTrigger("Hit");
  }
  
  public bool CheckTarget()
  {
    if (target == null) return false;
    return true;
  }
  
  public void DestroyMagicalProjectile()
  {
    DespawnOrDestroy();
  }
  
  private void DespawnOrDestroy()
  {
    if (!IsNgoRunning)
    {
      Destroy(gameObject);
      return;
    }

    if (!IsServer) return;
    
    var no = GetComponent<NetworkObject>();
    if (no != null && no.IsSpawned)
    {
      no.Despawn(true);
    }
    else
    {
      Destroy(gameObject);
    }
    
  }
}
