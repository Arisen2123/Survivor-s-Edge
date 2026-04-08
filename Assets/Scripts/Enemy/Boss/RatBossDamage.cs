using System;
using UnityEngine;

public class RatBossDamage : MonoBehaviour
{
    public int baseDamage = 10;
    private RatBossFSM.EnemyState currentState;
    public AttackStats.AttackEffectType effects;
    public AttackStats.DamageType DamageTypeScale;
    

    private void OnCollisionEnter2D(Collision2D other)
    {
        currentState = GetComponent<RatBossFSM>().currentState;
        if (other.gameObject.GetComponent<Player>() != null && currentState == RatBossFSM.EnemyState.Attack)
        {
            var player = other.gameObject.GetComponent<PlayerDamageFacade>();
            if (player == null) return;
            
            player.ApplyHit(RushAttack());
        } 
    }
    private AttackStats.AttackData RushAttack()
    {
        return new AttackStats.AttackData()
        {
            damage = baseDamage,
            effects = effects,
            DamageTypeScale = DamageTypeScale
        };
    }
}
