using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalHandlerMultiplayer : NetworkBehaviour
{
    [Header("Portal Visuals")]
    public List<GameObject> SpriteOnPortal;

    private Coroutine portalVisualCoroutine;

    [Header("UI")]
    private TMP_Text countdownText;

    [Header("Settings")]
    [SerializeField] private float countdownDuration = 5f;

    private bool _raidLoading;

    // =======================
    // Networked State
    // =======================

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

    public NetworkVariable<bool> countdownActive = new(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<bool> portalVisualsActive = new(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    // =======================
    // Server-only
    // =======================

    private readonly HashSet<ulong> _readyClients = new();

    // =======================
    // Unity Lifecycle
    // =======================

    private void Start()
    {
        // Find countdown UI (kept from your setup)
        if (countdownText == null)
        {
            var texts = GameObject.Find("UI PopUp Canvas")
                .GetComponentsInChildren<TMP_Text>(true);

            foreach (var t in texts)
            {
                if (t.gameObject.name == "Start Raid Timer")
                {
                    countdownText = t;
                    break;
                }
            }
        }

        foreach (var rune in SpriteOnPortal)
            rune.SetActive(false);
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        UpdatePlayerCount();
        TimeRemaining.Value = countdownDuration;

        NetworkManager.OnClientConnectedCallback += _ => UpdatePlayerCount();
        NetworkManager.OnClientDisconnectCallback += _ => UpdatePlayerCount();
    }

    private void Update()
    {
        HandleVisualTimer();

        // =======================
        // Visuals (Clients Only)
        // =======================

        if (portalVisualsActive.Value && portalVisualCoroutine == null)
        {
            portalVisualCoroutine = StartCoroutine(HandlePortalVisuals());
        }
        else if (!portalVisualsActive.Value && portalVisualCoroutine != null)
        {
            StopCoroutine(portalVisualCoroutine);
            portalVisualCoroutine = null;

            foreach (var rune in SpriteOnPortal)
                rune.SetActive(false);
        }

        if (ReadyCount.Value == 0)
        {
            foreach (var rune in SpriteOnPortal)
                rune.SetActive(false);
        }

        // =======================
        // Server Logic
        // =======================

        if (!IsServer || _raidLoading)
            return;

        ReadyCount.Value = _readyClients.Count;

        // Timer = visual indicator only (ANY player)
        if (countdownActive.Value)
        {
            TimeRemaining.Value = Mathf.Max(
                0f,
                TimeRemaining.Value - Time.deltaTime);
        }
        else
        {
            TimeRemaining.Value = countdownDuration;
        }

        // Countdown starts when ANY player is ready
        countdownActive.Value = ReadyCount.Value > 0;

        // Portal visuals + raid start ONLY when ALL players are ready
        portalVisualsActive.Value =
            ReadyCount.Value == TotalPlayers.Value &&
            ReadyCount.Value > 0;
    }

    // =======================
    // Trigger Zone (Server Only)
    // =======================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        var netObj = other.GetComponentInParent<NetworkObject>();
        if (netObj == null) return;
        if (other.GetComponentInParent<Player>() == null) return;

        _readyClients.Add(netObj.OwnerClientId);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsServer) return;

        var netObj = other.GetComponentInParent<NetworkObject>();
        if (netObj == null) return;
        if (other.GetComponentInParent<Player>() == null) return;

        _readyClients.Remove(netObj.OwnerClientId);
    }

    // =======================
    // Portal Visuals → Raid
    // =======================

    private IEnumerator HandlePortalVisuals()
    {
        Debug.Log("HandlePortalVisuals started");
        float stepDelay = countdownDuration / SpriteOnPortal.Count;

        foreach (var rune in SpriteOnPortal)
        {
            rune.SetActive(true);
            yield return new WaitForSeconds(stepDelay);
        }

        // Server triggers raid ONLY if everyone is still inside
        if (IsServer && !_raidLoading && portalVisualsActive.Value)
        {
            StartRaidLoad();
        }
    }

    // =======================
    // Scene Loading (Server)
    // =======================

    private void StartRaidLoad()
    {
        Debug.Log("StartRaidLoad");
        _raidLoading = true;

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);

        string sceneName = SceneManager.GetActiveScene().name;
        string raidSceneName = sceneName;

        if (sceneName.Contains("1"))
            raidSceneName = sceneName.Replace("1", "2");
        else if (sceneName.Contains("2"))
            raidSceneName = sceneName.Replace("2", "3");
        else if (sceneName.Contains("3"))
            raidSceneName = sceneName.Replace("3", "4");
        else if (sceneName.Contains("4"))
            raidSceneName = sceneName.Remove(sceneName.Length - 2);
        else
            raidSceneName = sceneName + " 1";

        Debug.Log($"StartRaidLoad scene: {raidSceneName}");
        NetworkManager.SceneManager.LoadScene(
            raidSceneName,
            LoadSceneMode.Single);
    }

    // =======================
    // UI
    // =======================

    private void HandleVisualTimer()
    {
        if (countdownText == null)
            return;

        if (!countdownActive.Value)
        {
            countdownText.gameObject.SetActive(false);
            return;
        }

        countdownText.gameObject.SetActive(true);
        countdownText.text = $"Players ready: {ReadyCount.Value} / {TotalPlayers.Value}";
    }

    // =======================
    // Utilities
    // =======================

    private void UpdatePlayerCount()
    {
        TotalPlayers.Value = NetworkManager.ConnectedClientsIds.Count;
    }
}
