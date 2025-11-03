using UnityEngine;
using UnityEngine.UI;

public class DisableToggle : MonoBehaviour
{ 
    void Start()
    {
        Toggle t = GetComponent<Toggle>();
        t.interactable = false;
    }
}
