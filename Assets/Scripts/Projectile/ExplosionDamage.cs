using System;
using UnityEngine;
using System.Collections;
using IDamageable = InterfaceDamageable.IDamageable;

public class ExplosionDamage : MonoBehaviour
{
    public LayerMask enemyLayer;
    public Sprite CenterExplosion;
    public Sprite RingExlosion;
    private SpriteRenderer SR;
    public ProjectileDamageSource source;

    private void OnEnable()
    {
        float value = (1.75f * 1.75f) / 1.65625f;
        transform.localScale = new Vector3(value, value, transform.localScale.z);
    }

    private void Awake()
    {
        SR = GetComponent<SpriteRenderer>();
        source = GetComponent<ProjectileDamageSource>();
    }

    public void Active()
    {
        SR.sprite = CenterExplosion;
        float radius = 1.75f;
        Vector2 center = transform.position;
        Collider2D[] ExpoloadingInRadius = Physics2D.OverlapCircleAll(center, radius, enemyLayer );
        foreach (var enemy in ExpoloadingInRadius)
        {
            if (!enemy.isTrigger)
            {
                enemy.gameObject.GetComponent<IDamageable>().TakeHit(ExplosionDamageEnemy(), source);
            }
            
        }
        StartCoroutine(DestroyExplosion());
    }
    
    public AttackStats.AttackData ExplosionDamageEnemy()
    {
        return new AttackStats.AttackData()
        {
            damage = 20,
            effects = AttackStats.AttackEffectType.None,
            DamageTypeScale = AttackStats.DamageType.Inteligent
        };
    }
    private IEnumerator DestroyExplosion()
    {
        yield return new WaitForSeconds(0.1f);
        SR.sprite = RingExlosion;
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}
