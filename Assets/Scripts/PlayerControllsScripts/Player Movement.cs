using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class Movement : MonoBehaviour
{
    public InputActionAsset inputActions;
    public InputAction moveAction;

    [SerializeField] public float basicMovespeed = 3.0f;
    [HideInInspector] public float currentMovespeed;
    [HideInInspector] public float dashSpeed;
    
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
        if (inputActions == null) return;
        
        moveAction = inputActions.FindAction("Move");
        if (moveAction == null) return;
        
        moveAction.Enable();
        
        m_rb = GetComponent<Rigidbody2D>();
        currentMovespeed = basicMovespeed;
    }

    void Update()
    {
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
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        switch (state)
        {
            case State.Normal:
                m_rb.linearVelocity = moveValue.normalized * currentMovespeed;
                break;
            case State.Dashing:
                m_rb.linearVelocity = moveValue.normalized * dashSpeed;
                break;
        }
    }
    
}


