using System.Collections;
using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.AI;

public class AttackEffects : MonoBehaviour
{
    //private EnemyHealth health;
    private IDamageable health;
    public NavMeshAgent agent;
    private bool isBurning = false;
    private bool isSlow = false;
    private float baseMovementSpeed;
    
    private ProjectileDamageSource damageSource;
    // [SerializeField] private BaseStatistic CurrentStatisticsHero;
    private void Awake()
    {
        //health = GetComponent<EnemyHealth>();
        health = GetComponent<IDamageable>();
        if (TryGetComponent(out agent))
        {
            baseMovementSpeed = agent.speed;
        }
    }

    public void ApplyEffect(AttackStats.AttackEffectType effect, ProjectileDamageSource source)
    {
        Debug.Log(source.GetDex());
        damageSource = source;
        switch (effect)
        {
            case AttackStats.AttackEffectType.Ice:
                StartCoroutine(IceSlow());
                break;
            case AttackStats.AttackEffectType.Fire:
                StartCoroutine(Burn());
                break;
        }
    }
    
    IEnumerator Burn()
    {
        if (isBurning) yield break;
        isBurning = true;

        for (int i = 0; i < 3; i++)
        {
            health.TakeHit(FireDamage());
            yield return new WaitForSeconds(1f);
        }
        isBurning = false;
    }

    IEnumerator IceSlow()
    {
        if (isSlow || agent is null) yield break;
        isSlow = true;
        agent.speed *= (0.7f - (float)damageSource.GetInt()/10);
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1f);
        }
        agent.speed = baseMovementSpeed;
        isSlow = false;
    }

    public AttackStats.AttackData FireDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = 2 + (2*damageSource.GetInt()/10),
            effects = AttackStats.AttackEffectType.None
        };
    }
    
}
