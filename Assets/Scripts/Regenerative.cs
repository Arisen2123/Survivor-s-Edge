using UnityEngine;

[CreateAssetMenu(fileName = "Regenerative", menuName = "Scriptable Objects/Regenerative")]
public class Regenerative : ScriptableObject
{
    public string spellName;
    public Sprite icon;
    public int amount;

    public enum ResourceType
    {
        MANA,
        HEALTH
    }
    public ResourceType resourceType;
}
