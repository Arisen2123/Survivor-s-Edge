using System.Collections;
using Unity.Netcode;
using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;
using UnityEngine.AI;

public class PlayerGetEffect : MonoBehaviour
{
    //private EnemyHealth health;
    private IDamageable health;
    public NavMeshAgent agent;
    private Movement keybordMovement;
    
    private bool isBurning = false;
    private bool isSlow = false;
    private bool isPoising = false;
    
    private float baseMovementSpeed;
    [SerializeField] private BaseStatistic CurrentStatisticsHero;

    private PlayerNetStats netStats;
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private void Awake()
    {
        //health = GetComponent<EnemyHealth>();
        keybordMovement = GetComponent<Movement>();
        health = GetComponent<IDamageable>();
        netStats = GetComponent<PlayerNetStats>();
        
        if(agent is not null) baseMovementSpeed = agent.speed;
        else baseMovementSpeed = keybordMovement.basicMovespeed;
    }

    public void ApplyEffect(AttackStats.AttackEffectType effect)
    {
        Debug.Log($"[PlayerGetEffect] ApplyEffect {effect} on {gameObject.name}, Server={NetworkManager.Singleton?.IsServer}");
        switch (effect)
        {
            case AttackStats.AttackEffectType.Ice:
                StartCoroutine(IceSlow());
                break;
            case AttackStats.AttackEffectType.Fire:
                StartCoroutine(Burn());
                break;
            case AttackStats.AttackEffectType.Poison:
                StartCoroutine(Poison());
                break;
        }
    }
    
    IEnumerator Burn()
    {
        if (isBurning) yield break;
        isBurning = true;

        for (int i = 0; i < 3; i++)
        {
            ApplyTickDamage(FireDamage());
            yield return new WaitForSeconds(1f);
        }
        isBurning = false;
    }

    IEnumerator IceSlow()
    {
        if (isSlow || agent is null) yield break;
        isSlow = true;
        agent.speed *= 0.7f;
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1f);
        }
        agent.speed = baseMovementSpeed;
        isSlow = false;
    }
    
    IEnumerator Poison()
    {
        if (isPoising) yield break;
        isPoising = true;
        agent.speed *= 0.5f;
        keybordMovement.currentMovespeed *= 0.5f;
        for (int i = 0; i < 5; i++)
        {
            ApplyTickDamage(PoisonDamage());
            yield return new WaitForSeconds(1f);
        }
        agent.speed = baseMovementSpeed;
        keybordMovement.currentMovespeed = baseMovementSpeed;
        isPoising = false;
    }

    private void ApplyTickDamage(AttackStats.AttackData tick)
    {
        if (!IsNgoRunning)
        {
            health?.TakeHit(tick);
            return;
        }
        
        if (!NetworkManager.Singleton.IsServer) return;
        if (netStats == null)  return;
        
        netStats.ServerApplyDamage(tick.damage);
    }

    public AttackStats.AttackData FireDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = 2,
            effects = AttackStats.AttackEffectType.None
        };
    }
    
    public AttackStats.AttackData PoisonDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = 3,
            effects = AttackStats.AttackEffectType.None
        };
    }

}
