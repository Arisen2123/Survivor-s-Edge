using UnityEngine;

[CreateAssetMenu(fileName = "Statistics", menuName = "Scriptable Objects/Statistics")]
public class Statistics : ScriptableObject
{
    public enum StatisticName
    {
        Vitality,
        Strength,
        Agility,
        Intelligence,
    }

    public StatisticName statisticName;
    public string description;
    public float value;
    private float basicValue;
    private float buffValue;

    public virtual void ApplyBuff(float buffPercentage)
    {
        basicValue = value;
        buffValue = value * buffPercentage;
        value += buffValue;
    }

    public virtual void RemoveBuff()
    {
        value -= buffValue;
    }
}
