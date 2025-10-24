using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu]
public class DashAbility : Ability
{
    private Rigidbody2D m_rb;
    public int dashSpeed;
    public override void Activate(GameObject parent)
    {
        parent.GetComponent<Movement>().enabled = false;
        
        m_rb = parent.GetComponent<Rigidbody2D>();
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector2 direction = (mousePosition - m_rb.position).normalized;
        // Movement movement = parent.GetComponent<Movement>();
        
        // m_rb.linearVelocity = movement.moveAction.ReadValue<Vector2>().normalized * dashSpeed;
        m_rb.linearVelocity = direction * dashSpeed;
    }

    public override void Deactivate(GameObject parent)
    {
        parent.GetComponent<Movement>().enabled = true;
    }
}
