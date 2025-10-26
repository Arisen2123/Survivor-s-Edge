using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu]
public class  GlobalAbilities : ScriptableObject
{
    public List<Ability> unlockedAbilities = new();
    
    public List<Ability> lockedAbilities = new();
    
    public void UnlockAbility(Ability ability)
    {
        unlockedAbilities.Add(ability);
    }
}
