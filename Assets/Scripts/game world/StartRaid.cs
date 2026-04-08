using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartRaid : MonoBehaviour
{
    public string gameScene;
    private SaveAllToFile saveManager;

    private void Awake()
    {
        saveManager = GameObject.Find("Controller").GetComponent<SaveAllToFile>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

        if (!ngoRunning)
        {
            saveManager.SaveAll();
            SceneManager.LoadScene(gameScene);
            TimeManager.Instance.StartTimer();
        }
    }
}
