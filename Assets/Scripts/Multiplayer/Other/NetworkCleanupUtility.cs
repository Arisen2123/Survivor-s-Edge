using Unity.Netcode;
using UnityEngine;

public static class NetworkCleanupUtility
{
    public static void DestroyNetworkPersistents()
    {
        var roots = Object.FindObjectsByType<PersistentNetworkRoot>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (var r in roots)
        {
            if (r != null)
                Object.Destroy(r.gameObject);
        }
        
        var nm = Object.FindFirstObjectByType<NetworkManager>(FindObjectsInactive.Include);
        if (nm != null && nm.gameObject.scene.name == "DontDestroyOnLoad")
        {
            Object.Destroy(nm.gameObject);
        }
    }
}
