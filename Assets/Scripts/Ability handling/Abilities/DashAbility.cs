using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu]
public class DashAbility : Ability
{
    private Rigidbody2D m_rb;
    public float dashSpeed = 80f;
    public float minimumDashSpeed = 20f;
    public float dashSpeedDrop = 10f;
    private Movement m_Movement;
    
    [SerializeField] private Statistics agilityStat;
    public override void Activate(GameObject parent)
    {
        m_Movement = parent.GetComponent<Movement>();
        m_Movement.dashSpeedDrop = dashSpeedDrop - agilityStat.value/100;
        m_Movement.minimumDashSpeed = minimumDashSpeed;
        m_Movement.dashSpeed = dashSpeed + agilityStat.value/50;
        m_Movement.state = Movement.State.Dashing;
    }
}
