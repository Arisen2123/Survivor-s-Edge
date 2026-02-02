using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MultiplayerEndRunButtonhandler : MonoBehaviour
{
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button closeButton;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        
        if (IsNgoRunning && GetComponent<EndRunUI>().isDefeat)
        {
            backToMenuButton.gameObject.SetActive(false);
            continueButton.gameObject.SetActive(false);
            closeButton.gameObject.SetActive(true);
        }
        else
        {
            backToMenuButton.gameObject.SetActive(true);
            continueButton.gameObject.SetActive(true);
            closeButton.gameObject.SetActive(false);
        }
        
    }
    
    private void ChangeColors(Image image, int alpha)
    {
        Color c = image.color;
        c.a = alpha/255f;
        image.color = c;
    }
}
