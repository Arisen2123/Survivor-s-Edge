using UnityEngine;
using UnityEngine.Tilemaps;

public class MiniMapLevels : MonoBehaviour
{
    public RoomsLevelGenerator.GridEnum[,] gridHandler;
    public Tilemap wallTileMiniMap;
    public Tilemap floorTileMiniMap;
    public Tile WallIcon;
    public Tile FloorIcon;
    public Tile fogIcon;
    
    public void CreateMiniMap()
    {
        gridHandler = RoomsLevelGenerator.gridHandler;
        for (int x = 0; x < gridHandler.GetLength(0); x++)
        {
            for (int y = 0; y < gridHandler.GetLength(1); y++)
            {
                if (gridHandler[x, y] == RoomsLevelGenerator.GridEnum.FLOOR)
                {
                    floorTileMiniMap.SetTile(new Vector3Int(x,y,0), FloorIcon);
                }
                else if (gridHandler[x, y] == RoomsLevelGenerator.GridEnum.WALL)
                {
                    wallTileMiniMap.SetTile(new Vector3Int(x,y,0),WallIcon);
                }
                else
                {
                    floorTileMiniMap.SetTile(new Vector3Int(x,y,0), fogIcon);
                }
            }
        }
    }
}
