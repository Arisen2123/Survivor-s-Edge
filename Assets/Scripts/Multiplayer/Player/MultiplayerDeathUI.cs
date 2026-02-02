using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MultiplayerDeathUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Button respawnButton;
    [SerializeField] private TMP_Text timerText;
    
    [SerializeField] private Button spectateNextButton;
    [SerializeField] private Button spectatePrevButton;
    
    [SerializeField] private TMP_Text spectatingLabel;
    
    private MultiplayerSpectatorCamera spectate;

    private NetworkPlayerRespawn bound;

    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        if (respawnButton != null)
            respawnButton.onClick.AddListener(OnRespawnClicked);

        HideImmediate();
    }
    
    private void Update()
    {
        if (!IsNgoRunning) return;
        if (spectatingLabel == null) return;
        if (spectate == null) return;

        var t = spectate.CurrentTarget;
        if (t == null)
        {
            spectatingLabel.text = "Spectating: (none)";
            return;
        }

        var nick = t.GetComponent<HandleNicknames>();
        spectatingLabel.text = nick != null
            ? $"Spectating: {nick.Nickname.Value.ToString()}"
            : "Spectating: (unknown)";
    }

    public void Show(NetworkPlayerRespawn respawn)
    {
        if (!IsNgoRunning) return;

        bound = respawn;
        
        spectate = respawn != null ? respawn.GetComponent<MultiplayerSpectatorCamera>() : null;

        if (root != null) root.SetActive(true);
        if (respawnButton != null) respawnButton.interactable = true;

        if (spectateNextButton != null)
        {
            spectateNextButton.onClick.RemoveAllListeners();
            spectateNextButton.onClick.AddListener(() => spectate?.SpectateNext());
            spectateNextButton.interactable = true;
        }

        if (spectatePrevButton != null)
        {
            spectatePrevButton.onClick.RemoveAllListeners();
            spectatePrevButton.onClick.AddListener(() => spectate?.SpectatePrev());
            spectatePrevButton.interactable = true;
        }
        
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
        spectate = null;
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
