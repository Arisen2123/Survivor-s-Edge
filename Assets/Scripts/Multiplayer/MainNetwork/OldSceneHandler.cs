using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OldSceneHandler : NetworkBehaviour
{
    // public override void OnNetworkSpawn()
    // {
    //     NetworkManager.SceneManager.OnLoadEventCompleted += OnLoadCompleted;
    // }
    //
    // public override void OnNetworkDespawn()
    // {
    //     NetworkManager.SceneManager.OnLoadEventCompleted -= OnLoadCompleted;
    // }
    private void OnLoadCompleted(string sceneName, LoadSceneMode mode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        // string sceneName = SceneManager.GetActiveScene().name;
        string sceneToUnload = sceneName;

        if (sceneName.Contains("1"))
            sceneToUnload = sceneName.Remove(sceneName.Length - 2);
        else if (sceneName.Contains("2"))
            sceneToUnload = sceneName.Replace("2", "1");
        else if (sceneName.Contains("3"))
            sceneToUnload = sceneName.Replace("3", "2");
        else
            sceneToUnload = "StartingLocation";
        
        var previousScene = SceneManager.GetSceneByName(sceneToUnload);
        NetworkManager.SceneManager.UnloadScene(previousScene);
    }
}
