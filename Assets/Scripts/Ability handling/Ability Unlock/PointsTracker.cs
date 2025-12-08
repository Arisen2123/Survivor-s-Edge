using TMPro;
using UnityEngine;

public class PointsTracker : MonoBehaviour
{
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private TextMeshProUGUI text;
    void Update()
    {
        text.text = $"Available points: {playerExperience.abilityPoints}";
    }
}
