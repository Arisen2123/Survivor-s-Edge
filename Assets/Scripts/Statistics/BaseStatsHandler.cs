using UnityEngine;

public class BaseStatsHandler : MonoBehaviour
{
    public BaseStatistic stats;

    [SerializeField] private PlayerResource playerHealth;
    [SerializeField] private PlayerResource playerMana;

    void Start()
    {
        if (playerHealth.value > playerHealth.maxValue)
        {
            playerHealth.value = playerHealth.maxValue;
        }

        if (playerMana.value > playerMana.maxValue)
        {
            playerMana.value = playerMana.maxValue;
        }
    }
    
    void LateUpdate()
    {
        playerHealth.maxValue = playerHealth.baseMaxValue + stats.baseVit*10;
        playerMana.maxValue = playerMana.baseMaxValue + stats.baseInt*10;
    }
}
