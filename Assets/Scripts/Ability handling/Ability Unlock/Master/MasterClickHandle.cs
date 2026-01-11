using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

public class MasterClickHandle : MonoBehaviour, IPointerClickHandler
{
    private string currentClass;
    private Transform player;

    public int interactionDistance;
    
    public GameObject unlockScreenMage;
    public GameObject unlockScreenHunter;
    public enum MasterClass
    {
        Mage,
        Hunter
    }
    public MasterClass masterClass;

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private Transform GetLocalPlayerTransform()
    {
        if (!IsNgoRunning)
        {
            var go = GameObject.Find("Player");
            if (go != null) return go.transform;
        }
        var po = NetworkManager.Singleton.LocalClient.PlayerObject;
        if (po != null) return po.transform;
        
        return null;
    }

    private MasterClass? GetLocalPlayerClass()
    {
        if (!IsNgoRunning)
        {
            var cls  = PlayerPrefs.GetString("CurrentClass");
            if (cls == "Mage") return MasterClass.Mage;
            if (cls == "Hunter") return MasterClass.Hunter;
            return null;
        }
        
        var po = NetworkManager.Singleton.LocalClient.PlayerObject;
        if (po == null) return null;
        
        var netClass = po.GetComponent<PlayerNetClass>();
        if (netClass != null)
        {
            if (netClass.ClassId.Value == 0) return MasterClass.Mage;
            if (netClass.ClassId.Value == 1) return MasterClass.Hunter;
        }
        
        return null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // if (Vector3.Distance(player.position, transform.position) >= interactionDistance) return;
        //
        // switch (currentClass)
        // {
        //     case "Hunter":
        //         if (masterClass == MasterClass.Hunter)
        //         {
        //             Instantiate(unlockScreenHunter);
        //         }
        //         break;
        //     
        //     case "Mage":
        //         if (masterClass == MasterClass.Mage)
        //         {
        //             Instantiate(unlockScreenMage);
        //         }
        //         break;
        // }
        var playerTransform = GetLocalPlayerTransform();
        if (playerTransform == null) return;
        
        if (Vector3.Distance(playerTransform.position, transform.position) > interactionDistance) return;
        
        var cls = GetLocalPlayerClass();
        if (cls == null) return;

        if (cls.Value == MasterClass.Mage && masterClass == MasterClass.Mage)
        {
            if (unlockScreenMage != null) Instantiate(unlockScreenMage);
        }
        else if (cls.Value == MasterClass.Hunter && masterClass == MasterClass.Hunter)
        {
            if (unlockScreenHunter != null) Instantiate(unlockScreenHunter);
        }
    }
}
