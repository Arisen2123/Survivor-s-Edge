using System.Collections;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class HandleNicknames : NetworkBehaviour
{
   [SerializeField] private TextMeshProUGUI nicknameText;

   public NetworkVariable<FixedString32Bytes> Nickname = 
      new(new FixedString32Bytes("Player"), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

   private LobbyState lobbyState;

   public override void OnNetworkSpawn()
   {
      Nickname.OnValueChanged += OnNicknameChanged;
      StartCoroutine(InitNickname());
   }

   private IEnumerator InitNickname()
   {
      yield return new WaitUntil(() => NetworkManager.Singleton != null && 
                                       LobbyState.Instance != null && 
                                       NetworkManager.Singleton.LocalClient.PlayerObject != null);

      lobbyState = LobbyState.Instance;
      ulong myClientId = NetworkManager.Singleton.LocalClientId;

      foreach (var playerData in lobbyState.Players)
      {
         if (playerData.ClientId == myClientId)
         {
            if (!IsOwner) yield break;
            SetNicknameServerRpc(playerData.Nickname);
            break;
         }
      }

      UpdateText(Nickname.Value.ToString());
   }

   [ServerRpc]
   private void SetNicknameServerRpc(FixedString32Bytes lobbyNick)
   {
      if(!IsServer) return;
      Nickname.Value = lobbyNick.IsEmpty ? new FixedString32Bytes("Player") : lobbyNick;
   }

   private void OnNicknameChanged(FixedString32Bytes prev, FixedString32Bytes next)
   {
      UpdateText(next.ToString());
   }

   private void UpdateText(string newNickname)
   {
      if (nicknameText != null) nicknameText.text = newNickname;
   }

   public override void OnNetworkDespawn()
   {
      Nickname.OnValueChanged -= OnNicknameChanged;
      StopAllCoroutines();
   }
}
