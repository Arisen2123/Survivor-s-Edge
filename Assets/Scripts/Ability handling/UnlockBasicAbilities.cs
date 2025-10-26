using System.Linq;
using UnityEngine;

public sealed class UnlockBasicAbilities : MonoBehaviour
{
    public GlobalAbilities abilities;
    public Ability basicAbility1;
    public Ability basicAbility2;
    public Ability basicAbility3;

    void Awake()
    {
        if (abilities == null) return;
        if (basicAbility1 != null && abilities.unlockedAbilities.Contains(basicAbility1) == false) abilities.UnlockAbility(basicAbility1);
        if (basicAbility2 != null && abilities.unlockedAbilities.Contains(basicAbility2) == false) abilities.UnlockAbility(basicAbility2);
        if (basicAbility3 != null && abilities.unlockedAbilities.Contains(basicAbility3) == false) abilities.UnlockAbility(basicAbility3);
    }
}
