using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;
using Unity.Netcode;

[RequireComponent(typeof(NetworkObject))]
public class Movement : MonoBehaviour
{
    public InputActionAsset inputActions;
    public InputAction moveAction;
    private SpriteRenderer sr;

    [SerializeField] public float basicMovespeed = 3.0f;
    public Animator anim;
    [HideInInspector] public float currentMovespeed;
    [HideInInspector] public float dashSpeed;
    
    [Header("Multiplayer")]
    private NetworkObject netObj;
    private Vector2 serverMoveInput;
    private bool NetActive => netObj != null && netObj.IsSpawned;
    private bool IsNetServer => NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
    
    Rigidbody2D m_rb;

    public enum State
    {
        Normal,
        Dashing,
    }
    [HideInInspector] public State state;
    [HideInInspector] public float dashSpeedDrop;
    [HideInInspector] public float minimumDashSpeed;

    private void Awake()
    {
        netObj = GetComponent<NetworkObject>();
        
        if (inputActions == null) return;
        
        moveAction = inputActions.FindAction("Move", true);
        
        m_rb = GetComponent<Rigidbody2D>();
        currentMovespeed = basicMovespeed;

        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        var respawn = GetComponent<NetworkPlayerRespawn>();
        if (respawn != null && !respawn.IsAlive.Value) return;
        
        switch (state)
        {
            case State.Normal:
                break;
            case State.Dashing:
                dashSpeed -= dashSpeed * dashSpeedDrop * Time.deltaTime;

                if (dashSpeed < minimumDashSpeed)
                {
                    state = State.Normal;
                }
                break;
        }
    }
    
    private void FixedUpdate()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        Vector2 moveValue;
        if (!ngoRunning)
        {
            moveValue = moveAction.ReadValue<Vector2>();
            
            switch (state)
            {
                case State.Normal:
                    AnimationControll(moveValue, false);
                    m_rb.linearVelocity = moveValue.normalized * currentMovespeed;
                    break;
                case State.Dashing:
                    AnimationControll(moveValue, false);
                    m_rb.linearVelocity = moveValue.normalized * dashSpeed;
                    break;
            }
        }
        else
        {
            if (!IsNetServer) return;
            moveValue = serverMoveInput;
            switch (state)
            {
                case State.Normal:
                    AnimationControll(moveValue, true);
                    m_rb.linearVelocity = moveValue.normalized * currentMovespeed;
                    break;
                case State.Dashing:
                    AnimationControll(moveValue, true);
                    m_rb.linearVelocity = moveValue.normalized * dashSpeed;
                    break;
            }
        }
    }

    private void AnimationControll(Vector2 moveValue, bool ngoRunning)
    {
        if (ngoRunning)
        {
            Vector2 dir = moveValue.normalized;
            anim.SetBool("isMoving", moveValue.sqrMagnitude > 0.0001f);

            if (moveValue.sqrMagnitude > 0.0001f) {
                anim.SetFloat("moveX", dir.x);
                anim.SetFloat("moveY", dir.y);
            } 
        }
        else
        {
            if (moveValue.x == 0 && moveValue.y == 0)
            {
                anim.SetBool("isMoving", false);
            }
            else
            {
                anim.SetBool("isMoving", true);
            }
            
            anim.SetFloat("moveX", math.abs(moveValue.x));
            if (moveValue.x > 0)
            {
                // var x = transform.localScale;
                // x.x = -1;
                // transform.localScale = x;
                sr.flipX = true;
            }
            else if (moveValue.x < 0)
            {
                // var x = transform.localScale;
                // x.x = 1;
                // transform.localScale = x;
                sr.flipX = false;
            }
            anim.SetFloat("moveY",moveValue.y);
        }
    }
    
    public void ServerSetMoveInput(Vector2 v)   // add
    {
        serverMoveInput = Vector2.ClampMagnitude(v, 1f);
    }
    
}


