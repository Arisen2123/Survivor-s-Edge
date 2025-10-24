using UnityEngine;
using UnityEngine.InputSystem;

public class AbilityDirectionTracker : MonoBehaviour
{
    public Transform indicator;
    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        indicator.up = (mousePosition - (Vector2)transform.position).normalized;
    }
}
