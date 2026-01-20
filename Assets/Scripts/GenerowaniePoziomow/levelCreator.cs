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
    public Tilemap tilemapPosition;
    public Transform SpawnPoint;

    public GameObject PlayerHunter;
    private void Awake()
    {
        roomsCreate = GetComponent<RoomsLevelGenerator>();
        wallGen = GetComponent<WallGenerator>();
        navMeshBuild = GetComponent<NavMeshInit>();
        miniMap = GetComponent<MiniMapLevels>();
        InitEnemy = GetComponent<InitiatingEnemys>();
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
    //TODO na postac łowcy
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
    //yield return new WaitForSeconds(0.1f);
    SpawnPoint.position += tilemapPosition.transform.position;
    PlayerHunter.SetActive(false);
    PlayerHunter.transform.position = SpawnPoint.position;
    PlayerHunter.SetActive(true);
    InitEnemy.Init();
}
}
