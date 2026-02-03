using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SessionReturnToMenuRpc : NetworkBehaviour
{
    [SerializeField] private string menuSceneName = "MainMenu";

    [ClientRpc]
    public void ReturnToMenuClientRpc(ClientRpcParams rpcParams = default)
    {
        // Run on clients (host will also receive it, but host will shut down anyway).
        DisconnectReason.LocalUserInitiated = true; // prevents error popup flows in your UI
        SceneManager.LoadScene(menuSceneName);
    }
}
