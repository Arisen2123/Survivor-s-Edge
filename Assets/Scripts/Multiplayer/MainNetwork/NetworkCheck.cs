using UnityEngine;

public class NetworkCheck : MonoBehaviour
{
    [Header("Network Objects")]
    [SerializeField] private GameObject networkObject;
    [SerializeField] private GameObject networkManager;

    void Awake()
    {
        var roots = GameObject.FindGameObjectsWithTag("NetworkRoot").Length;
        if (roots != 2)
        {
            NetworkCleanupUtility.DestroyNetworkPersistents();
            var manager =Instantiate(networkManager);
            Instantiate(networkObject);
        }
    }
    void Update()
    {
        var roots = GameObject.FindGameObjectsWithTag("NetworkRoot").Length;
        if (roots != 2)
        {
            NetworkCleanupUtility.DestroyNetworkPersistents();
            var manager =Instantiate(networkManager);
            Instantiate(networkObject);
        }
    }
}
