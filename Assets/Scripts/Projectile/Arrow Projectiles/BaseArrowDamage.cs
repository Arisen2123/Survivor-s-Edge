using Unity.Netcode;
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

    private ProjectileDamageSource source;

    private GameObject delayedTarger;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
        source = GetComponent<ProjectileDamageSource>();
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
        if (other.gameObject.layer != enemyLayer)
        {
            DisableProjectile();
            return;
        }

        if (!IsNgoRunning)
        {
            ApplyDamage(other.gameObject);
            DisableProjectile();
            return;
        }

        if (!NetworkManager.Singleton.IsServer)
        {
            DisableProjectile();
            return;
        }
        
        gameObject.GetComponent<SpriteRenderer>().sprite = null;
        
        delayedTarger = other.gameObject;
        Invoke(nameof(ApplyDamageDelayed), 0.1f);
        
        Invoke(nameof(DisableProjectile),0.15f);
    }

    private int DamageCalculation()
    {
        int damageScale = 0;
        switch (DamageTypeScale)
        {
            case AttackStats.DamageType.Inteligent:
                if (source != null) damageScale = source.GetInt();
                break;
            case AttackStats.DamageType.Dexterity:
                if (source != null) damageScale = source.GetDex();
                break;
            default:
                damageScale = 1;
                break;
        }
        //return baseDamage + (baseDamage * damageScale)/5;
        return baseDamage * ((100 + damageScale * 20) / 100);
    }

    private bool isCriticalHit()
    {
        int crit = source != null ? source.GetCrit() : 0;
        return Random.value*10 < crit;
    }

    private void ApplyDamage(GameObject target)
    {
        var enemy = target.GetComponent<IDamageable>();
        if (enemy == null) return;
        
        var damageData = ArrowDamage();
        if (isCriticalHit())
        {
            damageData.damage = (int)(baseDamage * critMultiplier);
        }
        
        enemy.TakeHit(damageData, source);
    }

    private void ApplyDamageDelayed()
    {
        var enemy = delayedTarger.GetComponent<IDamageable>();
        if (enemy == null) return;
        
        var damageData = ArrowDamage();
        if (isCriticalHit())
        {
            damageData.damage = (int)(baseDamage * critMultiplier);
        }
        
        enemy.TakeHit(damageData, source);
    }

    private void DisableProjectile()
    {
        if (IsNgoRunning) gameObject.GetComponent<NetDispawnOnHit>().Despawn();
        else
        {
            gameObject.SetActive(false);
            if (boxCollider != null) boxCollider.enabled = false;   
        }
    }
}
