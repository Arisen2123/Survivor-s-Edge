using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MultiplayerDeathUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Button respawnButton;
    [SerializeField] private TMP_Text timerText;

    private NetworkPlayerRespawn bound;

    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        if (respawnButton != null)
            respawnButton.onClick.AddListener(OnRespawnClicked);

        HideImmediate();
    }

    public void Show(NetworkPlayerRespawn respawn)
    {
        if (!IsNgoRunning) return;

        bound = respawn;

        if (root != null) root.SetActive(true);
        if (respawnButton != null) respawnButton.interactable = true;

        SetTimer(0);
    }

    public void SetTimer(int secondsLeft)
    {
        if (timerText == null) return;

        timerText.text = secondsLeft > 0
            ? $"Respawn in {secondsLeft}s"
            : "Press Respawn to start timer";
    }

    public void OnRespawnFinished()
    {
        HideImmediate();
    }

    private void OnRespawnClicked()
    {
        if (!IsNgoRunning) return;
        if (bound == null) return;

        if (respawnButton != null)
            respawnButton.interactable = false;

        bound.RequestRespawnFromUI();
    }

    private void HideImmediate()
    {
        bound = null;
        if (root != null) root.SetActive(false);
    }
}
