using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class DropdownHandle : MonoBehaviour
{
    public GameObject Player;
    public GameObject controlsKeyboard;
    public GameObject controlsMouse;
    public TMP_Dropdown dropdown;
    
    private string m_ControlScheme;
    
    void Awake()
    {
        if (PlayerPrefs.GetString("ControlScheme") == "Keyboard")
        {
            controlsMouse.SetActive(false);
            controlsKeyboard.SetActive(true);
            dropdown.SetValueWithoutNotify(0);
        }
        else if (PlayerPrefs.GetString("ControlScheme") == "Mouse")
        {
            controlsMouse.SetActive(true);
            controlsKeyboard.SetActive(false);
            dropdown.SetValueWithoutNotify(1);
        }
        dropdown.RefreshShownValue();
        
    }
    public void HandleDropdown(int value)
    {
        if (value == 0)
        {
            m_ControlScheme = "Keyboard";
            Player.GetComponent<Movement>().enabled = true;
            Player.GetComponent<PlayerMouseControll>().enabled = false;
            Player.GetComponent<NavMeshAgent>().enabled = false;
            controlsKeyboard.SetActive(true);
            controlsMouse.SetActive(false);
        }
        else if (value == 1)
        {
            m_ControlScheme = "Mouse";
            Player.GetComponent<Movement>().enabled = false;
            Player.GetComponent<PlayerMouseControll>().enabled = true;
            Player.GetComponent<NavMeshAgent>().enabled = true;
            controlsKeyboard.SetActive(false);
            controlsMouse.SetActive(true);
        }
        PlayerPrefs.SetString("ControlScheme", m_ControlScheme);
    }
}
