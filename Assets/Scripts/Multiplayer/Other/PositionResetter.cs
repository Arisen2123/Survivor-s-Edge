using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PositionResetter : NetworkBehaviour
{
   public LayerMask groundLayer;
   public LayerMask playerLayer;
   public LayerMask wallLayer;
   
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
      if (sceneName != "StartingLocation") return;
      foreach (var client in NetworkManager.ConnectedClients.Values)
      {
         // if (!NetworkManager.ConnectedClients.TryGetValue(clientID, out var client)) continue;

         var player = client.PlayerObject;
         if (player == null) continue;
         
         int numberOfSample = 50;
         while (numberOfSample > 0)
         {
            Vector3 point = Vector3.zero;
            Vector3 random = Random.insideUnitCircle * (19f/2); //*math.pow(2, 0.5f)
            point += random; 
                
            if (Physics2D.OverlapPoint(point, groundLayer) && 
                !Physics2D.OverlapCircle(point, 1.5f, wallLayer) && 
                !Physics2D.OverlapCircle(point, 2.5f, playerLayer))
            {
               player.GetComponent<NetworkTransform>().Teleport(point, player.transform.rotation, player.transform.lossyScale);
                    
               break;
            }
                
            numberOfSample--;
         }
      }
   }
}
