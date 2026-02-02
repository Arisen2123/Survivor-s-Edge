using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    //public string gameScene;
    private int PlayerLayer = 10;
    public List<GameObject> SpriteOnPortal;
    private SaveAllToFile saveManager;
    private Coroutine LevelCountDown;
    private bool isActivePortal;
    public GameObject WinScreenUI;
    private bool isFinalLevel;

    private void Awake()
    {
        saveManager = GameObject.Find("Controller").GetComponent<SaveAllToFile>();
    }

    private void Start()
    {
        foreach (var runes in SpriteOnPortal)
        {
            runes.SetActive(false);
        }
        isFinalLevel = GameObject.Find("LevelManager").GetComponent<InitiatingEnemys>().IsFinalLevel;
        isActivePortal = !isFinalLevel ? true : false;
        if(isFinalLevel) WinScreenUI = GameObject.Find("EndRunUIGameObject").transform.Find("EndRunUI").gameObject;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != PlayerLayer) return;
        
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        if (!ngoRunning && isActivePortal)
        { 
            LevelCountDown = StartCoroutine(NextLevelCountDown());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer != PlayerLayer) return;
        
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        if(!ngoRunning && isActivePortal)
            StopCoroutine(LevelCountDown);
        foreach (var runes in SpriteOnPortal)
        {
            runes.SetActive(false);
        }
    }

    private int NextSceneIndex()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex == 4 ? 1 : currentSceneIndex + 1;
        return nextSceneIndex;
    }

    private IEnumerator NextLevelCountDown()
    {
        foreach (var runes in SpriteOnPortal)
        {
            runes.SetActive(true);
            yield return new WaitForSeconds(1f);
        }
        saveManager.SaveAll();
        if (isFinalLevel)
            WinScreen();
        else
        {
            SceneManager.LoadScene(NextSceneIndex());
        }

    }

    public void NextLevelActivePortal()
    {
        isActivePortal = true;
    }

    public void WinScreen()
    {
        WinScreenUI.GetComponent<EndRunUI>().isDefeat = false;
        WinScreenUI.SetActive(true);
    }
}
