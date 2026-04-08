using UnityEngine;

public class DisableAllInChild : MonoBehaviour
{
    void Awake()
    {
        var children = gameObject.GetComponentsInChildren<Transform>();
    
        foreach (var child in children)
        {
            if (child.gameObject.name == gameObject.name) continue;
            child.gameObject.SetActive(false);
        }
    }
}
