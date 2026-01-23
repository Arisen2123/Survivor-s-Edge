using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;


public class levelCreator : MonoBehaviour
{
    public RoomsLevelGenerator roomsCreate;
    public WallGenerator wallGen;
    public NavMeshInit navMeshBuild;
    public MiniMapLevels miniMap;
    public InitiatingEnemys InitEnemy;
    public InitiatingLevelObjects InitEnvironment;
    public FogGenerator miniMapFog;
    public Tilemap tilemapPosition;
    public Transform SpawnPoint;
    [SerializeField] private GameObject hunter;
    [SerializeField] private GameObject mage;
    
    private void Awake()
    {
        roomsCreate = GetComponent<RoomsLevelGenerator>();
        wallGen = GetComponent<WallGenerator>();
        navMeshBuild = GetComponent<NavMeshInit>();
        miniMap = GetComponent<MiniMapLevels>();
        InitEnemy = GetComponent<InitiatingEnemys>();
        InitEnvironment = GetComponent<InitiatingLevelObjects>();
        miniMapFog = GetComponent<FogGenerator>();
    } 

    private void Start()
    {
        
        StartCoroutine(GenerateLevel());
    }


/*
    private void Start()
{
    roomsCreate.CreateRooms();
    MST.Init();
    wallGen.InitWalls();
    Physics2D.SyncTransforms();
    navMeshBuild.BakeNavMesh();
    miniMap.CreateMiniMap();
    SpawnPoint.position += tilemapPosition.transform.position;
    PlayerHunter.SetActive(false);
    PlayerHunter.transform.position = SpawnPoint.position;
    PlayerHunter.SetActive(true);
    InitEnemy.Init();
}
*/ 

private IEnumerator GenerateLevel()
{
    roomsCreate.CreateRooms();
    MST.Init();
    wallGen.InitWalls();
    yield return new WaitForEndOfFrame();
    navMeshBuild.BakeNavMesh();
    miniMap.CreateMiniMap();
    miniMapFog.InitFog();
    //yield return new WaitForSeconds(0.1f);
    SpawnPoint.position += tilemapPosition.transform.position;
    CurrentClassPosition();
    InitEnvironment.Init();
    yield return new WaitForEndOfFrame();
    InitEnemy.Init();
}

private void CurrentClassPosition()
{
    string currentClass = PlayerPrefs.GetString("CurrentClass");

    switch (currentClass)
    {
        case "Hunter":
            if (hunter == null) break;
            hunter.SetActive(false);
            hunter.transform.position = SpawnPoint.position;
            hunter.SetActive(true);
            break;
        case "Mage":
            if (mage == null) break;
            mage.SetActive(false);
            mage.transform.position = SpawnPoint.position;
            mage.SetActive(true);
            break;
        // case "Knight":
        //     if (knight == null) break;
        //     knight.SetActive(true);
        //     break;
    }
}
}
