using UnityEngine;

public class DefineClass : MonoBehaviour
{
    [SerializeField] private GameObject hunter;
    [SerializeField] private GameObject mage;
    // [SerializeField] private GameObject knight;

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
                // knight.SetActive(false);
                break;
            case "Mage":
                if (mage == null) break;
                mage.SetActive(true);
                hunter.SetActive(false);
                // knight.SetActive(false);
                break;
            // case "Knight":
            //     if (knight == null) break;
            //     knight.SetActive(true);
            //     hunter.SetActive(false);
            //     mage.SetActive(false);
            //     break;
            default:
                hunter.SetActive(true);
                mage.SetActive(false);
                // knight.SetActive(false);
                break;
        }
    }
}
