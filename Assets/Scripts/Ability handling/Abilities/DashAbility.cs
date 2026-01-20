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
    
    private PlayerMouseControll m_MouseMovement;
    
    public override void Activate(GameObject parent)
    {
        if (parent.GetComponent<Movement>().isActiveAndEnabled)
        {
            m_Movement = parent.GetComponent<Movement>();
            m_Movement.dashSpeedDrop = dashSpeedDrop - (float)stats.baseDex/100;
            m_Movement.minimumDashSpeed = minimumDashSpeed;
            m_Movement.dashSpeed = dashSpeed + (float)stats.baseDex/50;
            m_Movement.state = Movement.State.Dashing;
        }
        else
        {
            m_MouseMovement = parent.GetComponent<PlayerMouseControll>();
            m_MouseMovement.dashSpeedDrop = dashSpeedDrop - (float)stats.baseDex/100;
            m_MouseMovement.dashSpeed = dashSpeed + (float)stats.baseDex / 50;
            m_MouseMovement.minimumDashSpeed = minimumDashSpeed;
            m_MouseMovement.StartDash();
            //m_MouseMovement.MoveState = Movement.State.Dashing;
        }
    }
}
