using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class RaidReadyZone : NetworkBehaviour
{
    [SerializeField] private string raidSceneName = "SampleScene";
    [SerializeField] private float countdownDuration = 10f;
    
    [SerializeField] private bool isPortal;
    public List<GameObject> SpriteOnPortal;
    
    [SerializeField] private TMP_Text countdownText;

    public NetworkVariable<float> TimeRemaining = new(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<int> ReadyCount = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<int> TotalPlayers = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private readonly HashSet<ulong> _readyClients = new();

    public NetworkVariable<bool> countdownActive = new();
    
    // private bool _countdownActive;
    private bool _raidLoading;
    
    private Coroutine _raidLoadingRoutine;

    private void Awake()
    {
        if (countdownText == null)
        {
            var comps = GameObject.Find("UI PopUp Canvas").GetComponentsInChildren<TMP_Text>(true);
            foreach (var c in comps)
            {
                if (c.gameObject.name == "Start Raid Timer")
                {
                    countdownText = c;
                    break;
                }
            }
        }

        if (SpriteOnPortal == null || SpriteOnPortal.Any(s => s == null))
        {
            var spHandler = GetComponent<NextLevel>();
            if (spHandler != null) SpriteOnPortal = spHandler.SpriteOnPortal;
        }
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        TotalPlayers.Value = NetworkManager.ConnectedClientsIds.Count;
        TimeRemaining.Value = countdownDuration;
    }

    private void Update()
    {
        HandleVisualTimer();
        if (!IsServer) return;
        if (_raidLoading) return;

        TotalPlayers.Value = NetworkManager.ConnectedClientsIds.Count;
        ReadyCount.Value = _readyClients.Count;

        if (TotalPlayers.Value > 0 && ReadyCount.Value == TotalPlayers.Value)
        {
            if (isPortal)
            {
                if (_raidLoadingRoutine == null) StartCoroutine(HandlePortalVisuals());
                else return;
            }
            
            StartRaidLoad();
            return;
        }

        if (countdownActive.Value)
        {
            TimeRemaining.Value -= Time.deltaTime;
            if (TimeRemaining.Value <= 0f)
            {
                StartRaidLoad();
                return;
            }
        }
        else
        {
            TimeRemaining.Value = countdownDuration;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        var netObj = other.GetComponentInParent<NetworkObject>();
        if (netObj == null) return;
        
        if (other.GetComponentInParent<Player>() == null) return;

        var clientId = netObj.OwnerClientId;
        var before = _readyClients.Count;
        _readyClients.Add(clientId);
        
        Debug.Log($"Trigger entered by {clientId}");

        if (before == 0 && _readyClients.Count == 1)
        {
            countdownActive.Value = true;
            TimeRemaining.Value = countdownDuration;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsServer) return;

        var netObj = other.GetComponentInParent<NetworkObject>();
        if (netObj == null) return;
        if (other.GetComponentInParent<Player>() == null) return;

        var clientId = netObj.OwnerClientId;
        _readyClients.Remove(clientId);
        
        if (_readyClients.Count == 0)
        {
            countdownActive.Value = false;
            TimeRemaining.Value = countdownDuration;
            StopCoroutine(_raidLoadingRoutine);
        }
    }

    private void StartRaidLoad()
    {
        _raidLoading = true;
        countdownText.gameObject.SetActive(false);
        NetworkManager.SceneManager.LoadScene(raidSceneName, LoadSceneMode.Single);
    }

    private void HandleVisualTimer()
    {
        if (countdownActive.Value)
        {
            if (countdownText == null)
            {
                Debug.LogWarning("CountdownText is null");
                return;
            }
            
            countdownText.gameObject.SetActive(true);
            countdownText.text = $"Next raid starts in: {TimeRemaining.Value:0.0}s \n" +
                                 $"Players ready: {ReadyCount.Value} / {TotalPlayers.Value}";

            if (isPortal && TimeRemaining.Value <= 3f) _raidLoadingRoutine = StartCoroutine(HandlePortalVisuals());
        }
        else
        {
            countdownText.gameObject.SetActive(false);
        }
    }

    private IEnumerator HandlePortalVisuals()
    {
        foreach (var runes in SpriteOnPortal)
        {
            runes.SetActive(true);
            yield return new WaitForSeconds(0.75f);
        }
        
        if (IsServer) StartRaidLoad();
    }
}
