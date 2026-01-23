using System.Collections.Generic;
using UnityEngine;

public enum PlayerClassId : byte {mage = 0, Hunter = 1};

[CreateAssetMenu(fileName = "ClassAbilityCatalog", menuName = "Scriptable Objects/ClassAbilityCatalog")]
public class ClassAbilityCatalog : ScriptableObject
{
    public PlayerClassId classId;
    public List<Ability> abilities;

    public bool Contains(int abilityId)
    {
        foreach (var ability in abilities)
        {
            if (ability != null && ability.abilityId == abilityId) return true;
        }
        return false;
    }
}
