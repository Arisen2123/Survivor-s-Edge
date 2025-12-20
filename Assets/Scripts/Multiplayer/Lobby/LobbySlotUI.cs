using TMPro;
using Unity.Netcode;
using UnityEngine;

public sealed class LobbySlotUI : MonoBehaviour
{
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Dropdown classDropdown;

    private bool _suppress;
    private ulong _boundClientId;
    private bool _occupied;

    public void BindEmpty()
    {
        _occupied = false;
        _boundClientId = 0;

        _suppress = true;
        playerNameText.text = "-";
        classDropdown.value = 0;
        classDropdown.interactable = false;
        _suppress = false;
    }

    public void BindPlayer(ulong clientId, string nickname, int classId)
    {
        _occupied = true;
        _boundClientId = clientId;

        _suppress = true;
        playerNameText.text = nickname;
        classDropdown.value = classId;
        _suppress = false;

        bool isLocal = NetworkManager.Singleton != null &&
                       clientId == NetworkManager.Singleton.LocalClientId;

        classDropdown.interactable = isLocal;
    }

    // Hook this to TMP_Dropdown.OnValueChanged in the Inspector.
    public void OnClassChanged(int value)
    {
        if (_suppress) return;
        if (!_occupied) return;
        if (NetworkManager.Singleton == null) return;
        if (_boundClientId != NetworkManager.Singleton.LocalClientId) return;
        if (LobbyState.Instance == null) return;
        
        Debug.Log($"Dropdown changed locally: {_boundClientId} -> {value}");

        LobbyState.Instance.SubmitClassServerRpc((byte)value);
    }
}