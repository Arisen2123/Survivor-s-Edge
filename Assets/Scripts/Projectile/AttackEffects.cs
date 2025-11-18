using System.Collections;
using UnityEngine;

public class AttackEffects : MonoBehaviour
{
    private EnemyHealth health;
    private bool isBurning = false;
    [SerializeField] private BaseStatistic CurrentStatisticsHero;
    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
    }

    public void ApplyEffect(AttackStats.AttackEffectType effect)
    {
        switch (effect)
        {
            case AttackStats.AttackEffectType.Ice:
                Debug.Log("przeciwnik stoi");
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
    
    public AttackStats.AttackData FireDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = 2 + (2*CurrentStatisticsHero.baseInt/10),
            effects = AttackStats.AttackEffectType.None
        };
    }
    
}
