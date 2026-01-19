using System.Collections;
using UnityEngine;


public class levelCreator : MonoBehaviour
{
    public RoomsLevelGenerator roomsCreate;
    public WallGenerator wallGen;
    public NavMeshInit navMeshBuild;
    public MiniMapLevels miniMap;
    
    public Transform SpawnPoint;
    private void Awake()
    {
        roomsCreate = GetComponent<RoomsLevelGenerator>();
        wallGen = GetComponent<WallGenerator>();
        navMeshBuild = GetComponent<NavMeshInit>();
        miniMap = GetComponent<MiniMapLevels>();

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
    navMeshBuild.BakeNavMesh();
    miniMap.CreateMiniMap();
    SpawnPoint.position += new Vector3(10,10,0);
}
*/

private IEnumerator GenerateLevel()
{
    roomsCreate.CreateRooms();
    yield return new WaitForSeconds(5f);

    MST.Init();
    yield return new WaitForSeconds(3f);

    wallGen.InitWalls();
    yield return new WaitForSeconds(3f);

    //navMeshBuild.BakeNavMesh();
    //yield return new WaitForSeconds(3f);

    miniMap.CreateMiniMap();
    yield return new WaitForSeconds(3f);

    SpawnPoint.position += new Vector3(10, 10, 0);
}
}
