using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class UnlockBasicAbilities : MonoBehaviour
{
    public GlobalAbilities mageAbilities;
    public GlobalAbilities hunterAbilities;
    // public Ability basicAbility1;
    // public Ability basicAbility2;
    // public Ability basicAbility3;
    // public Ability basicAbility4;
    public List<Ability> HunterAbilities = new List<Ability>();
    public List<Ability> MageAbilities = new List<Ability>();

    private string currentClass;

    void Awake()
    {
        if (mageAbilities == null && hunterAbilities) return;
        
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
        
        // if (basicAbility1 != null && abilities.unlockedAbilities.Contains(basicAbility1) == false)
        // {
        //     basicAbility1.currentCooldownTime = 0;
        //     abilities.UnlockAbility(basicAbility1);
        // }
        //
        // if (basicAbility2 != null && abilities.unlockedAbilities.Contains(basicAbility2) == false)
        // {
        //     basicAbility2.currentCooldownTime = 0;
        //     abilities.UnlockAbility(basicAbility2);
        // }
        //
        // if (basicAbility3 != null && abilities.unlockedAbilities.Contains(basicAbility3) == false)
        // {
        //     basicAbility3.currentCooldownTime = 0;
        //     abilities.UnlockAbility(basicAbility3);
        // }
        //
        // if (basicAbility4 != null && abilities.unlockedAbilities.Contains(basicAbility4) == false)
        // {
        //     basicAbility4.currentCooldownTime = 0;
        //     abilities.UnlockAbility(basicAbility4);
        // }
    }
}
