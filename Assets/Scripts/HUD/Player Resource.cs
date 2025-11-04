using UnityEngine;

[CreateAssetMenu(fileName = "PlayerResource", menuName = "Scriptable Objects/PlayerResource")]
public class PlayerResource : ScriptableObject
{
    public float value;
    public int maxValue;
    public int baseMaxValue;
}
