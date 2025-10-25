using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;

public class Movement : MonoBehaviour
{
    public InputActionAsset InputActions;
    public InputAction moveAction;

    [SerializeField] public float movespeed = 3.0f;
    public Animator anim;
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
        AnimationControll(moveValue);
        rb.linearVelocity = moveValue.normalized * movespeed;
    }

    private void AnimationControll(Vector2 moveValue)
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
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
        anim.SetFloat("moveY",moveValue.y);
    }
}


