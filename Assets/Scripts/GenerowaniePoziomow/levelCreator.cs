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
        roomsCreate.CreateRooms();
        MST.Init();
        wallGen.InitWalls();
        navMeshBuild.BakeNavMesh();
        miniMap.CreateMiniMap();
        SpawnPoint.position += new Vector3(10,10,0);
    }
}
