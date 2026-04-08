using Unity.Netcode;
using UnityEngine;

public sealed class MultiplayerAbilityHudRebinder : MonoBehaviour
{
    [SerializeField] private AbilityHolder abilityHolder;

    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void OnEnable()
    {
        TryBind();
    }

    private void Update()
    {
        // If the scene loaded before PlayerObject existed, bind once it appears.
        if (IsNgoRunning && (abilityHolder == null || abilityHolder.netAbilities == null))
            TryBind();
    }

    private void TryBind()
    {
        if (abilityHolder == null)
            abilityHolder = GetComponentInChildren<AbilityHolder>(true);

        if (abilityHolder == null)
            return;

        if (!IsNgoRunning)
        {
            // Singleplayer: do nothing; AbilityHolder.StartSingleplayer() uses FindFirstObjectByType<Player>().
            return;
        }

        var po = NetworkManager.Singleton.LocalClient?.PlayerObject;
        if (po == null)
            return;

        if (abilityHolder.netAbilities == null)
            abilityHolder.netAbilities = po.GetComponent<PlayerNetAbilities>();

        // If you also need stats for mana mask etc.
        // (AbilityHolder already looks these up in StartMultiplayer, but binding early is fine.)
        // abilityHolder.netStats = po.GetComponent<PlayerNetStats>();

        
    }
}
