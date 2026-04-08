using Unity.Netcode;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private static TimeManager localInstance;
    
    public static TimeManager Instance
    {
        get
        {
            if (localInstance == null)
            {
                localInstance = FindFirstObjectByType<TimeManager>();
            }
            return localInstance;
        }
    }

    public float currentTime;
    private bool isRunning;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    void Awake()
    {
        // Allow one TimeManager per client, persistent across scenes
        if (localInstance == null)
        {
            localInstance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (localInstance != this)
        {
            // Another TimeManager already exists for this client - destroy duplicate
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        if (localInstance == this)
        {
            localInstance = null;
        }
    }

    void Update()
    {
        if (isRunning)
        {
            currentTime += Time.deltaTime;
        }
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        currentTime = 0;
    }

    public float GetTime()
    {
        return currentTime;
    }
}