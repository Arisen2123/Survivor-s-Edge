using UnityEngine;
using UnityEngine.Tilemaps;

public class CreateCorridor : MonoBehaviour
{
    public RoomsLevelGenerator.GridEnum[,] gridHandler;
    public Tilemap tileMap;
    public Tile floor;
    
    public static Tilemap tileMapStatic;
    public static Tile floorStatic;

    void Awake()
    {
        tileMapStatic = tileMap;
        floorStatic = floor;
    }
    public static void CreateCorridorRooms(Vector3Int start, Vector3Int end)
    {
        Vector3Int current = start;
        
        while (current.x != end.x)
        {
            RoomsLevelGenerator.gridHandler[current.x, current.y] = RoomsLevelGenerator.GridEnum.FLOOR;
            RoomsLevelGenerator.gridHandler[current.x, current.y + 1] = RoomsLevelGenerator.GridEnum.FLOOR;
            RoomsLevelGenerator.gridHandler[current.x, current.y - 1] = RoomsLevelGenerator.GridEnum.FLOOR;
            tileMapStatic.SetTile(current, floorStatic);
            tileMapStatic.SetTile(current+Vector3Int.up, floorStatic);
            tileMapStatic.SetTile(current+Vector3Int.down, floorStatic);
            current.x += current.x < end.x ? 1 : -1;
        }

        while (current.y != end.y)
        {
            RoomsLevelGenerator.gridHandler[current.x, current.y] = RoomsLevelGenerator.GridEnum.FLOOR;
            RoomsLevelGenerator.gridHandler[current.x+1, current.y] = RoomsLevelGenerator.GridEnum.FLOOR;
            RoomsLevelGenerator.gridHandler[current.x-1, current.y] = RoomsLevelGenerator.GridEnum.FLOOR;
            tileMapStatic.SetTile(current, floorStatic);
            tileMapStatic.SetTile(current+Vector3Int.right, floorStatic);
            tileMapStatic.SetTile(current+Vector3Int.left, floorStatic);
            current.y += current.y < end.y ? 1 : -1;
        }
        tileMapStatic.SetTile(end, floorStatic);
    }
}
