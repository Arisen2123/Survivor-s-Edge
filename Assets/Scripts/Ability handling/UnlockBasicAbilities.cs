using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class UnlockBasicAbilities : MonoBehaviour
{
    public GlobalAbilities mageAbilities;
    public GlobalAbilities hunterAbilities;
    public List<Ability> HunterAbilities = new List<Ability>();
    public List<Ability> MageAbilities = new List<Ability>();

    private string currentClass;

    void Awake()
    {
        if (mageAbilities == null || hunterAbilities == null) return;
        
        currentClass = PlayerPrefs.GetString("CurrentClass");

        if (currentClass == "Mage")
        {
            foreach (Ability ability in MageAbilities)
            {
                if (mageAbilities.unlockedAbilities.Contains(ability) == false)
                {
                    mageAbilities.UnlockAbility(ability);
                }
            }
        }
        else if (currentClass == "Hunter")
        {
            foreach (Ability ability in HunterAbilities)
            {
                if (hunterAbilities.unlockedAbilities.Contains(ability) == false)
                {
                    hunterAbilities.UnlockAbility(ability);
                }
            }
        }
    }
}
