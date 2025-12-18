using System.Collections.Generic;
using UnityEngine;

public class AttackStats : MonoBehaviour
{
    [System.Serializable]
    public class AttackData
    {
        public int damage;
        public DamageType? DamageTypeScale;
        public AttackEffectType effects;
    }
    
    public enum AttackEffectType
    {
        None,
        Ice,
        Fire,
        Poison
    }
    public enum DamageType
    {
        Inteligent,
        Dexterity,
    }
}
