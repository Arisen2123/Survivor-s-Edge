using System.Collections;
using Unity.Netcode;
using UnityEngine;

public sealed class MultiplayerHUDSpawner : NetworkBehaviour
{
   [SerializeField] private GameObject hudNetPrefab;
   
   private GameObject hudNet;

   public override void OnNetworkSpawn()
   {
      if (!IsOwner) return;
      if (hudNetPrefab == null)
      {
         Debug.LogError("MultiplayerHudSpawner: hudNetPrefab not set.");
         return;
      }
      
      hudNet = Instantiate(hudNetPrefab);
      StartCoroutine(BindNextFrame());
   }

   public override void OnNetworkDespawn()
   {
      if (hudNet != null)
      {
         Destroy(hudNet);
      }
   }
   
   private IEnumerator BindNextFrame()
   {
      yield return null;
      hudNet.GetComponent<ResourceLevelNet>().TryBindLocalPlayer();
      hudNet.GetComponent<ResourceLevelNet>().BindTo(GetComponent<PlayerNetStats>());
      hudNet.GetComponent<AbilityHolder>().TryBindLocalPlayer();
   }
}
