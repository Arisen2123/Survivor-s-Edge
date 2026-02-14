using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LateJoinBlocker : MonoBehaviour
{
    [SerializeField] private string[] blockJoinInScenes = { "RaidZone" };

    private static bool raidStarted;
    private bool hooked;

    private void OnEnable()
    {
        TryHook();
        if (!hooked) StartCoroutine(TryHookRoutine());
    }

    private void OnDisable()
    {
        Unhook();
        StopAllCoroutines();
    }

    private IEnumerator TryHookRoutine()
    {
        while (!hooked)
        {
            TryHook();
            yield return null;
        }
    }

    private void TryHook()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        nm.NetworkConfig.ConnectionApproval = true;
        
        if (nm.ConnectionApprovalCallback == null)
            nm.ConnectionApprovalCallback = Approval;

        if (nm.SceneManager != null)
            nm.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;

        hooked = (nm.SceneManager != null);
    }

    private void Unhook()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) { hooked = false; return; }

        if (nm.ConnectionApprovalCallback == Approval)
            nm.ConnectionApprovalCallback = null;

        if (nm.SceneManager != null)
            nm.SceneManager.OnLoadEventCompleted -= OnLoadEventCompleted;

        hooked = false;
    }

    public static void ServerMarkRaidStarted() => raidStarted = true;
    public static void ServerResetRaidStarted() => raidStarted = false;

    private void OnLoadEventCompleted(string sceneName, LoadSceneMode mode,
        System.Collections.Generic.List<ulong> clientsCompleted,
        System.Collections.Generic.List<ulong> clientsTimedOut)
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;
        if (IsBlockedScene(sceneName)) raidStarted = true;
    }

    private void Approval(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
        {
            response.Approved = false;
            response.Reason = "Server only";
            response.CreatePlayerObject = false;
            return;
        }

        string active = SceneManager.GetActiveScene().name;
        if (raidStarted || IsBlockedScene(active))
        {
            response.Approved = false;
            response.Reason = "Raid already started";
            response.CreatePlayerObject = false;
            return;
        }

        response.Approved = true;
        response.Reason = string.Empty;
        response.CreatePlayerObject = true;
    }

    private bool IsBlockedScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName) || blockJoinInScenes == null) return false;
        for (int i = 0; i < blockJoinInScenes.Length; i++)
            if (blockJoinInScenes[i] == sceneName) return true;
        return false;
    }
}
