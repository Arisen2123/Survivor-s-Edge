using Unity.Netcode;
using UnityEngine;

public class NetworkLevelSync : NetworkBehaviour
{
    [SerializeField] private levelCreator creator;

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        if (creator == null) creator = GetComponent<levelCreator>();
    }

    public void ServerBroadcastGeneratedMap()
    {
        if (!IsNgoRunning || !IsServer) return;

        var grid = RoomsLevelGenerator.gridHandler;
        int width = grid.GetLength(0);
        int height = grid.GetLength(1);
        
        byte[] data = new byte[width * height];
        int i = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                data[i++] = (byte)grid[x, y];
            }
        }
        
        ApplyGeneratedMapClientRpc(width, height, data);
    }

    [ClientRpc]
    public void ApplyGeneratedMapClientRpc(int width, int height, byte[] data)
    {
        if (IsServer) return;

        RoomsLevelGenerator.gridHandler = new RoomsLevelGenerator.GridEnum[width, height];
        
        int i = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                RoomsLevelGenerator.gridHandler[x, y] = (RoomsLevelGenerator.GridEnum)data[i++];
            }
        }
        
        creator.PaintFloorsFromGrid();
        // creator.PaintWallsFromGrid();
        
        creator.wallGen.InitWalls();
        
        creator.miniMap.CreateMiniMap();
        creator.miniMapFog.InitFog();
        
        creator.navMeshBuild.BakeNavMesh();
        
        creator.tilemapPosition.RefreshAllTiles();
        creator.wallGen.wallTileMap.RefreshAllTiles();
        creator.miniMap.floorTileMiniMap.RefreshAllTiles();
        creator.miniMap.wallTileMiniMap.RefreshAllTiles();
    }
}
