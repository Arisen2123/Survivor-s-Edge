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
    
    void Start()
    {
        currentClass = PlayerPrefs.GetString("CurrentClass");
        player = GameObject.Find("Player").transform;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Vector3.Distance(player.position, transform.position) >= interactionDistance) return;
        
        switch (currentClass)
        {
            case "Hunter":
                if (masterClass == MasterClass.Hunter)
                {
                    Instantiate(unlockScreenHunter);
                }
                break;
            
            case "Mage":
                if (masterClass == MasterClass.Mage)
                {
                    Instantiate(unlockScreenMage);
                }
                break;
        }
    }
}
