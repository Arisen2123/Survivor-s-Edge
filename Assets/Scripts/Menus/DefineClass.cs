using Unity.Cinemachine;
using UnityEngine;

public class DefineClass : MonoBehaviour
{
    public CinemachineCamera cinemachine;
    
    [SerializeField] private GameObject hunter;
    [SerializeField] private GameObject mage;
    // [SerializeField] private GameObject knight;
    [SerializeField] private BaseStatistic CurrentStatistics;

    void Awake()
    {
        GetCurrentClass();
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
                // knight.SetActive(false);
                cinemachine.Target.TrackingTarget = hunter.transform;
                break;
            case "Mage":
                if (mage == null) break;
                mage.SetActive(true);
                hunter.SetActive(false);
                CurrentStatistics.characterStats = BaseStatistic.CharacterStats.Mage;
                // knight.SetActive(false);
                cinemachine.Target.TrackingTarget = mage.transform;
                break;
            // case "Knight":
            //     if (knight == null) break;
            //     knight.SetActive(true);
            //     hunter.SetActive(false);
            //     mage.SetActive(false);
            //     cinemachine.Target.TrackingTarget = knight.transform;
            //     break;
            default:
                hunter.SetActive(false);
                mage.SetActive(true);
                // knight.SetActive(false);
                break;
        }
    }
}
