using UnityEngine;

public class BaseStatsHandler : MonoBehaviour
{
    public Statistics intelligenceStat;
    public Statistics strengthStat;
    public Statistics agilityStat;
    public Statistics vitalityStat;

    [SerializeField] private PlayerResource playerHealth;
    [SerializeField] private PlayerResource playerMana;

    private float baseIntelligence;
    private float baseStrength;
    private float baseAgility;
    private float baseVitality;
    
    void Start()
    {
        playerHealth.maxValue = (int)(playerHealth.baseMaxValue + vitalityStat.value/10);
        playerMana.maxValue = (int)(playerMana.baseMaxValue + intelligenceStat.value/10);
    }
}
