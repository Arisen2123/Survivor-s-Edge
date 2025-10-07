using UnityEngine;
using UnityEngine.InputSystem;


public class Movement : MonoBehaviour
{
    public InputActionAsset InputActions;
    public InputAction moveAction;

    [SerializeField] public float movespeed = 3.0f;
    
    Rigidbody2D rb;
    


    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }
    
    private void Awake()
    {
        if (InputActions == null) return;
        
        moveAction = InputActions.FindAction("Move");
        if (moveAction == null) return;
        
        moveAction.Enable();

        
        rb = GetComponent<Rigidbody2D>();
    }
    
    private void FixedUpdate()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveValue.normalized * movespeed;
    }

   
}


