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
        m_Movement = parent.GetComponent<Movement>();
        
        if (IsMultiplayer())
        {
            var stats = parent.GetComponent<PlayerStatsFacade>();
            m_Movement.dashSpeedDrop = dashSpeedDrop - (float)stats.netStats.Agility.Value / 100;
            m_Movement.dashSpeed = dashSpeed + (float)stats.netStats.Agility.Value / 100;
            m_Movement.minimumDashSpeed = minimumDashSpeed;
            m_Movement.state = Movement.State.Dashing;
        }
        else
        {
            if (m_Movement.isActiveAndEnabled)
            {
                m_Movement.dashSpeedDrop = dashSpeedDrop - (float)spStats.baseDex/100;
                m_Movement.dashSpeed = dashSpeed + (float)spStats.baseDex/50;
                m_Movement.minimumDashSpeed = minimumDashSpeed;
                m_Movement.state = Movement.State.Dashing;
            }
            else
            {
                m_MouseMovement = parent.GetComponent<PlayerMouseControll>();
                m_MouseMovement.dashSpeedDrop = dashSpeedDrop - (float)spStats.baseDex/100;
                m_MouseMovement.dashSpeed = dashSpeed + (float)spStats.baseDex / 50;
                m_MouseMovement.minimumDashSpeed = minimumDashSpeed;
                m_MouseMovement.StartDash();
            }
        }
    }
}
