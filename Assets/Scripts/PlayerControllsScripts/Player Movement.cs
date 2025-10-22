using UnityEngine;
using UnityEngine.InputSystem;


public class Movement : MonoBehaviour
{
    public InputActionAsset inputActions;
    public InputAction moveAction;

    [SerializeField] public float basicMovespeed = 3.0f;
    [HideInInspector] public float currentMovespeed;
    
    Rigidbody2D m_rb;

    // private void OnEnable()
    // {
    //     inputActions.FindActionMap("Player").Enable();
    // }
    //
    // private void OnDisable()
    // {
    //     inputActions.FindActionMap("Player").Disable();
    // }
    
    private void Awake()
    {
        if (inputActions == null) return;
        
        moveAction = inputActions.FindAction("Move");
        if (moveAction == null) return;
        
        moveAction.Enable();
        
        m_rb = GetComponent<Rigidbody2D>();
        currentMovespeed = basicMovespeed;
    }
    
    private void FixedUpdate()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        m_rb.linearVelocity = moveValue.normalized * currentMovespeed;
    }

   
}


