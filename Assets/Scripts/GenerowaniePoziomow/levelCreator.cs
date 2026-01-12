using UnityEngine;


public class levelCreator : MonoBehaviour
{
    public RoomsLevelGenerator roomsCreate;
    public WallGenerator wallGen;
    public NavMeshInit navMeshBuild;
    public MiniMapLevels miniMap;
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
    }
}
