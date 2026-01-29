using UnityEngine;

public class Distroy : MonoBehaviour
{
    private void OnDisable()
    {
        if (!gameObject.scene.isLoaded) return;
        Destroy(gameObject);
    }
}
