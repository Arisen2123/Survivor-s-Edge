using UnityEngine;

[CreateAssetMenu(fileName = "BaseStatistic", menuName = "Scriptable Objects/BaseStatistic")]
public class BaseStatistic : ScriptableObject
{
    public enum CharacterStats
    {
        Hunter,
        Mage,
        Knight,
    }

    public CharacterStats characterStats;
    public int baseVit = 40;
    public int baseStr = 5;
    public int baseDex = 5;
    public int baseInt = 5;
    public int BasePen = 5;
    
}
