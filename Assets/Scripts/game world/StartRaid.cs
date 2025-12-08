using System;
using Unity.VisualScripting;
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
        Debug.Log(other.gameObject.name);
        saveManager.SaveAll();
        SceneManager.LoadScene(gameScene);
    }

}
