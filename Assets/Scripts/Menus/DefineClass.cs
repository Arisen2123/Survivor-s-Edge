using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class DefineClass : MonoBehaviour
{
    public CinemachineCamera cinemachine;
    
    [SerializeField] private GameObject hunter;
    [SerializeField] private GameObject mage;
    [SerializeField] private BaseStatistic CurrentStatistics;

    void Awake()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        if (!ngoRunning)
        {
            GetCurrentClass();
        }
    }
    public void SetCurrentClass(string className)
    {
        PlayerPrefs.SetString("CurrentClass", className);
    }

    public void GetCurrentClass()
    {
        string currentClass = PlayerPrefs.GetString("CurrentClass");

        switch (currentClass)
        {
            case "Hunter":
                if (hunter == null) break;
                hunter.SetActive(true);
                mage.SetActive(false);
                CurrentStatistics.characterStats = BaseStatistic.CharacterStats.Hunter;
                // cinemachine.Target.TrackingTarget = hunter.transform;
                break;
            case "Mage":
                if (mage == null) break;
                mage.SetActive(true);
                hunter.SetActive(false);
                CurrentStatistics.characterStats = BaseStatistic.CharacterStats.Mage;
                // cinemachine.Target.TrackingTarget = mage.transform;
                break;
            default:
                hunter.SetActive(false);
                mage.SetActive(true);
                break;
        }
    }
}
