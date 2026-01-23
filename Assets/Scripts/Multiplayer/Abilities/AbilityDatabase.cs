using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AbilityDatabase", menuName = "Scriptable Objects/AbilityDatabase")]
public class AbilityDatabase : ScriptableObject
{
    public List<Ability> all;
    
    public Ability GetAbility(int id) => all.Find(a => a != null && a.abilityId == id);
}
