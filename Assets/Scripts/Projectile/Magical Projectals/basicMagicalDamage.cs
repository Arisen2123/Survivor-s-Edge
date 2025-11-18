using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
public class basicMagicalDamage : MonoBehaviour
{
    private CapsuleCollider2D boxCollider;
    private int enemyLayer = 7;
    public int baseDamage = 10;
    public AttackStats.AttackEffectType effects;
    
    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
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
        // gameObject.SetActive(false);
        // boxCollider.enabled = false;
        Debug.Log(other.gameObject.layer);
    }
}
