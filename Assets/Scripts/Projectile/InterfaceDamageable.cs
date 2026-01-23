using UnityEngine;

public class InterfaceDamageable : MonoBehaviour
{
    public interface IDamageable
    {
        void TakeHit(AttackStats.AttackData attack, ProjectileDamageSource damageSource = null);
    }
}


