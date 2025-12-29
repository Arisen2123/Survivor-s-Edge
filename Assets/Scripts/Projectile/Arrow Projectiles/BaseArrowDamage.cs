using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
public class BaseArrowDamage : MonoBehaviour
{
    private CapsuleCollider2D boxCollider;
    private int enemyLayer = 7;
    [SerializeField] private BaseStatistic CurrentStatistics;
    public int baseDamage = 10;
    public float critMultiplier = 1.5f;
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
            damage = DamageCalculation(),
            effects = effects,
            DamageTypeScale = DamageTypeScale
        };
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == enemyLayer)
        {
            IDamageable enemy = other.gameObject.GetComponent<IDamageable>();
            var damageData = ArrowDamage();
            if (isCriticalHit())
                damageData.damage = (int)(baseDamage * critMultiplier);
            enemy.TakeHit(damageData);
            Debug.Log(damageData.damage);
        }
        gameObject.SetActive(false);
        boxCollider.enabled = false;
    }

    private int DamageCalculation()
    {
        int damageScale;
        switch (DamageTypeScale)
        {
            case AttackStats.DamageType.Inteligent:
                damageScale = CurrentStatistics.baseInt;
                break;
            case AttackStats.DamageType.Dexterity:
                damageScale = CurrentStatistics.baseDex;
                break;
            default:
                damageScale = 1;
                break;
        }
        return baseDamage + (baseDamage * damageScale)/5;
    }

    private bool isCriticalHit()
    {
        return Random.value*10 <= CurrentStatistics.BaseCrit;
    }
}
