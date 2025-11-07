using UnityEngine;

public class BaseStatsHandler : MonoBehaviour
{
    public BaseStatistic stats;

    [SerializeField] private PlayerResource playerHealth;
    [SerializeField] private PlayerResource playerMana;
    
    void Start()
    {
        playerHealth.maxValue = playerHealth.baseMaxValue + stats.baseVit/10;
        playerMana.maxValue = playerMana.baseMaxValue + stats.baseInt/10;
    }
}
