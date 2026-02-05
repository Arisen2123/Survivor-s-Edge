using System;
using System.Diagnostics;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

public class MultiplayerEndRunButtonhandler : NetworkBehaviour
{
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button closeButton;
    
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private NetworkVariable<int> AlivePlayers = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);
    
    private void Start()
    {
        UpdateAlivePlayersCount();
        SetButtons();
        UpdateLoop();
    }


    private void ChangeColors(Image image, int alpha)
    {
        Color c = image.color;
        c.a = alpha/255f;
        image.color = c;
    }
    
    private void UpdateAlivePlayersCount()
    {
        if (!IsNgoRunning) return;
        int count = 0;
        var players = NetworkManager.Singleton.ConnectedClients.Values;
        foreach (var player in players)
        {
            if (player.PlayerObject.GetComponent<NetworkPlayerRespawn>().IsAlive.Value) count++;
        }
        AlivePlayers.Value = count;
    }

    private void UpdateLoop()
    {
        UpdateAlivePlayersCount();
        SetButtons();
        
        Invoke("UpdateLoop", .5f);
    }

    private void SetButtons()
    {
        if (IsNgoRunning && GetComponent<EndRunUI>().isDefeat && AlivePlayers.Value > 0)
        {
            backToMenuButton.gameObject.SetActive(false);
            continueButton.gameObject.SetActive(false);
            closeButton.gameObject.SetActive(true);
        }
        else
        {
            backToMenuButton.gameObject.SetActive(true);
            continueButton.gameObject.SetActive(true);
            closeButton.gameObject.SetActive(false);
        }
    }
}
