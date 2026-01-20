using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;

public class MeleeEnemyAttackRange : MonoBehaviour
{
    private PolygonCollider2D AttackRange;
    public PolygonCollider2D Direction;
    public int baseDamage = 10;
    public AttackStats.AttackEffectType effects;
    public AttackStats.DamageType DamageTypeScale;
    void Start()
    {
        AttackRange = GetComponent<PolygonCollider2D>();
    }
    
    void Update()
    {
        Vector2[] EnemyAttackDirection = AttackRange.GetPath(0);
        Vector2[] FovEnemyDirection = Direction.GetPath(0);
        EnemyAttackDirection[1] = FovEnemyDirection[1] / 5;
        EnemyAttackDirection[2] = FovEnemyDirection[2] / 5;
        AttackRange.SetPath(0, EnemyAttackDirection);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>() != null)
        {
            var player = other.gameObject.GetComponent<PlayerDamageFacade>();
            if (player == null) return;
            
            player.ApplyHit(MelleAttack());
            // IDamageable player = other.gameObject.GetComponent<IDamageable>();
            // player.TakeHit(MelleAttack());
        }
    }
    
    public AttackStats.AttackData MelleAttack()
    {
        return new AttackStats.AttackData()
        {
            damage = baseDamage,
            effects = effects,
            DamageTypeScale = DamageTypeScale
        };
    }
}
