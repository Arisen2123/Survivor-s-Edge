using Unity.Netcode;
using UnityEngine;

public class InstantinateSingleplayer : MonoBehaviour
{
    public GameObject player;
    void Awake()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

        if (!ngoRunning)
        {
            var playerGO = Instantiate(player);
            playerGO.name = "Player";
        }
    }
}
