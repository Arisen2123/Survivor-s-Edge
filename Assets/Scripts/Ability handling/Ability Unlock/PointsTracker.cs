using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PointsTracker : MonoBehaviour
{
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private TextMeshProUGUI text;
    
    private PlayerNetStats netStats;

    private bool IsNgoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    void OnEnable()
    {
        if (IsNgoRunning)
        {
            var po = NetworkManager.Singleton.LocalClient.PlayerObject;
            netStats = po.GetComponent<PlayerNetStats>();
        }
    }
    void Update()
    {
        if (IsNgoRunning)
        {
            text.text = $"Available points: {netStats.AbilityPoints.Value}";
            return;
        }
        text.text = $"Available points: {playerExperience.abilityPoints}";
    }
}
