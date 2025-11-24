using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
public class basicMagicalDamage : MonoBehaviour
{
    private int enemyLayer = 7;
    public int baseDamage = 10;
    public AttackStats.AttackEffectType effects;
    
    
    public AttackStats.AttackData MagicalDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = baseDamage,
            effects = effects
        };
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == enemyLayer)
        {
            IDamageable enemy = other.gameObject.GetComponent<IDamageable>();
            enemy.TakeHit(MagicalDamage());
        }
    }
}
