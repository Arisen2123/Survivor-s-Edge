using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;

public class EnemyPoisonDamage : MonoBehaviour
{
    private CapsuleCollider2D boxCollider;
    private int PlayerLayer = 10;
    public int baseDamage = 10;
    public AttackStats.AttackEffectType effects;
    public AttackStats.DamageType DamageTypeScale;
    
    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
    public AttackStats.AttackData ArrowDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = baseDamage,
            effects = effects,
            DamageTypeScale = DamageTypeScale
        };
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == PlayerLayer)
        {
            IDamageable enemy = other.gameObject.GetComponent<IDamageable>();
            enemy.TakeHit(ArrowDamage());
        }
        gameObject.SetActive(false);
        boxCollider.enabled = false;
    }
}
