using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;


public class levelCreator : NetworkBehaviour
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
    public LayerMask playerLayer;
    [SerializeField] private GameObject hunter;
    [SerializeField] private GameObject mage;

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private bool isLevelGenerated = false;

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

    public void OnEnable()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadCompleted;
        }
    }

    public void OnDisable()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnLoadCompleted;
        }
    }

    private void Start()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            if (!NetworkManager.Singleton.IsServer) return;
        }
        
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
        //yield return new WaitForSeconds(6f);
        MST.Init();
        //yield return new WaitForSeconds(6f);
        if (IsNgoRunning && IsServer)
        {
            GetComponent<NetworkLevelSync>().ServerBroadcastGeneratedMap();
        }
        
        wallGen.InitWalls();
        //yield return new WaitForSeconds(6f);
        yield return new WaitForEndOfFrame();
        
        navMeshBuild.BakeNavMesh();
        miniMap.CreateMiniMap();
        miniMapFog.InitFog();
        
        SpawnPoint.position += tilemapPosition.transform.position;

        if (!IsNgoRunning) CurrentClassPosition();
        
        InitEnvironment.Init();
        // return new WaitForSeconds(6f);
        yield return new WaitForEndOfFrame();
        
        InitEnemy.Init();

        
        
        isLevelGenerated = true;
    }
    
    public void SpawnNO()
    {
        Debug.LogWarning("spawn intiated");
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening) return;
        Debug.LogWarning("spawn intiated2");
        if (!NetworkManager.Singleton.IsServer) return;

        Debug.LogWarning("spawn intiated3");
        var no = tilemapPosition.gameObject.GetComponent<NetworkObject>();
        if (!no.IsSpawned)
        {
            no.Spawn();
            Debug.LogWarning($"spawned {no.gameObject.name}");
        }
        else
        {
            Debug.LogWarning($"{no.gameObject.name} is already spawned");
        }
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

    private void SpawnAllPlayers()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        var players = NetworkManager.Singleton.ConnectedClients.Values;

        if (!isLevelGenerated)
        {
            Debug.Log("Player spawn delayed");
            Invoke("SpawnAllPlayers", .1f);
            return;
        }
        
        Debug.Log("All players loaded, starting spawn sequence");
        
        foreach (var player in players)
        {
            int numberOfSample = 150;
            while (numberOfSample > 0)
            {
                Vector3 point = SpawnPoint.position;
                Vector3 random = Random.insideUnitCircle * (19f/2); //*math.pow(2, 0.5f)
                point += random; 
                
                if (Physics2D.OverlapPoint(point, InitEnvironment.groundLayer) && 
                    !Physics2D.OverlapCircle(point, 1.5f, InitEnvironment.wallLayer) && 
                    !Physics2D.OverlapCircle(point, 2.5f, playerLayer))
                {
                    var po = player.PlayerObject;
                    po.GetComponent<NetworkTransform>().Teleport(point, po.transform.rotation, po.transform.lossyScale);
                    Debug.Log($"Spawned {po.gameObject.name}");
                    break;
                }
                
                numberOfSample--;
            }
        }

        
    }
    
    private void OnLoadCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        // if (NetworkManager.Singleton.IsServer) return;

        SpawnAllPlayers();
        // if (isLevelGenerated)
        // {
        //     Debug.Log("all players loaded");
        //     SpawnAllPlayers();
        // }
        // else
        // {
        //     Debug.Log("Player spawn delayed");
        //     Invoke("SpawnAllPlayers", .1f);
        // }
    }

    public void PaintFloorsFromGrid()
    {
        var grid = RoomsLevelGenerator.gridHandler;
        int w = grid.GetLength(0);
        int h = grid.GetLength(1);

        // IMPORTANT: use a deterministic tile (or a single floor tile) for now
        // so visuals match on all clients.
        var floorTile = roomsCreate.roomsGen.floor[0]; // pick one, or make a dedicated reference

        // Clear then paint
        roomsCreate.roomsGen.tileMap.ClearAllTiles();

        for (int x = 0; x < w; x++)
        for (int y = 0; y < h; y++)
        {
            if (grid[x, y] == RoomsLevelGenerator.GridEnum.FLOOR)
                roomsCreate.roomsGen.tileMap.SetTile(new Vector3Int(x, y, 0), floorTile);
        }

        roomsCreate.roomsGen.tileMap.RefreshAllTiles();
    }
}
