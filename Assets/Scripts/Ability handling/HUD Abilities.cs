using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HUDAbilities", menuName = "Scriptable Objects/HUDAbilities")]
public class HUDAbilities : ScriptableObject
{
    public List<Ability> abilities;
}
