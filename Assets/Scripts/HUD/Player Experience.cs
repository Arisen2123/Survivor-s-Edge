using UnityEngine;

[CreateAssetMenu(fileName = "PlayerExperience", menuName = "Scriptable Objects/PlayerExperience")]
public class PlayerExperience : ScriptableObject
{
    public int value;
    public int maxValue;
    public int level;
    public int maxLevel;
    public int abilityPoints;

}
