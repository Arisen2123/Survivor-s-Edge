using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu]
public class  GlobalAbilities : ScriptableObject
{
    public List<Ability> unlockedAbilities = new();
    
    public void UnlockAbility(Ability ability)
    {
        if (!unlockedAbilities.Contains(ability))
        {
            unlockedAbilities.Add(ability);
        }
    }
}
