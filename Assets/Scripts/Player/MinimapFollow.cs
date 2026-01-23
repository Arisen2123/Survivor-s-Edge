using System;
using Unity.Netcode;
using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform Hunter;
    public Transform Mage;
    private Transform player;

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Start()
    {
        if (IsNgoRunning)
        {
            player = NetworkManager.Singleton.LocalClient.PlayerObject.transform;
        }
        else
        {
            if (GameObject.FindGameObjectWithTag("Hunter") != null) Hunter = GameObject.FindGameObjectWithTag("Hunter").transform;
        
            if (GameObject.FindGameObjectWithTag("Mage") != null) Mage = GameObject.FindGameObjectWithTag("Mage").transform;
        
            if (Hunter is not null && Hunter.gameObject.activeInHierarchy)
            {
                player = Hunter;
            }
            else if (Mage is not null && Mage.gameObject.activeInHierarchy)
            {
                player = Mage;
            }
        }
        
        if (player == null)
        {
            Debug.LogWarning("brak gracza");
        }
    }

    void LateUpdate()
    {
        transform.position = new Vector3(
            player.position.x,
            player.position.y,
            transform.position.z
        );
    }
}
