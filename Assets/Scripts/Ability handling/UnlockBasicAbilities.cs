using System.Linq;
using UnityEngine;

public sealed class UnlockBasicAbilities : MonoBehaviour
{
    public GlobalAbilities abilities;
    public Ability basicAbility1;
    public Ability basicAbility2;
    public Ability basicAbility3;
    public Ability basicAbility4;

    void Awake()
    {
        if (abilities == null) return;
        if (basicAbility1 != null && abilities.unlockedAbilities.Contains(basicAbility1) == false)
        {
            basicAbility1.currentCooldownTime = 0;
            abilities.UnlockAbility(basicAbility1);
        }

        if (basicAbility2 != null && abilities.unlockedAbilities.Contains(basicAbility2) == false)
        {
            basicAbility2.currentCooldownTime = 0;
            abilities.UnlockAbility(basicAbility2);
        }

        if (basicAbility3 != null && abilities.unlockedAbilities.Contains(basicAbility3) == false)
        {
            basicAbility3.currentCooldownTime = 0;
            abilities.UnlockAbility(basicAbility3);
        }

        if (basicAbility4 != null && abilities.unlockedAbilities.Contains(basicAbility4) == false)
        {
            basicAbility4.currentCooldownTime = 0;
            abilities.UnlockAbility(basicAbility4);
        }
    }
}
