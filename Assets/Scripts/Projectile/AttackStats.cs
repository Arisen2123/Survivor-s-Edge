using System.Collections.Generic;
using UnityEngine;

public class AttackStats : MonoBehaviour
{
    [System.Serializable]
    public class AttackData
    {
        public int damage;
        public AttackEffectType effects;
    }
    
    public interface IDamageable
    {
        void TakeHit(AttackData attack);
    }
    
    public enum AttackEffectType
    {
        None,
        doubledmg,
        Fire
    }
}
