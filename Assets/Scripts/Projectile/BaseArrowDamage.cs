using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
public class BaseArrowDamage : MonoBehaviour
{
    private CapsuleCollider2D boxCollider;
    private int enemyLayer = 7;
    public int baseDamage = 10;
    
    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
    public AttackStats.AttackData ArrowDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = baseDamage,
            effects = AttackStats.AttackEffectType.Fire
        };
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == enemyLayer)
        {
            IDamageable enemy = other.gameObject.GetComponent<IDamageable>();
            enemy.TakeHit(ArrowDamage());
        }
        gameObject.SetActive(false);
        boxCollider.enabled = false;
        Debug.Log(other.gameObject.layer);
    }
}
