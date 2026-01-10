using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PositionResetter : NetworkBehaviour
{
   public override void OnNetworkSpawn()
   {
      if (!IsServer) return;

      NetworkManager.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
   }

   public override void OnNetworkDespawn()
   {
      if (!IsServer) return;
      
      NetworkManager.SceneManager.OnLoadEventCompleted -= OnLoadEventCompleted;
   }

   public void OnLoadEventCompleted(string sceneName, LoadSceneMode mode,
      List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
   {
      int i = 0;
      foreach (var clientID in NetworkManager.ConnectedClientsIds)
      {
         if (!NetworkManager.ConnectedClients.TryGetValue(clientID, out var client)) continue;

         var player = client.PlayerObject;
         if (player == null) continue;

         player.transform.position = new Vector3(i * 0.5f, 0, 0);
         i++;
      }
   }
}
