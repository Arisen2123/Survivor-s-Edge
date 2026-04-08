using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;

public class WallGenerator : MonoBehaviour
{
    public RoomsLevelGenerator.GridEnum[,] gridHandler;
    public Tilemap wallTileMap;
    public Tile SideWall;
    public Tile UpDownWall;
    public Tile LeftUpCorners;
    public Tile RightUpCorners;
    public Tile LeftDownCorners;
    public Tile RightDownCorners;

    public void InitWalls()
    {
        gridHandler = RoomsLevelGenerator.gridHandler;
        
        wallTileMap.ClearAllTiles();
        
        for (int x = 0; x < gridHandler.GetLength(0); x++)
        {
            for (int y = 0; y < gridHandler.GetLength(1); y++)
            {
                if (gridHandler[x, y] == RoomsLevelGenerator.GridEnum.EMPTY && setTile(x, y) is not null)
                {
                    setWall(x, y, setTile(x, y));
                }
            }
        }
        
        for (int x = 0; x < gridHandler.GetLength(0); x++)
        {
            for (int y = 0; y < gridHandler.GetLength(1); y++)
            {
                if (gridHandler[x, y] == RoomsLevelGenerator.GridEnum.EMPTY && setCorners(x, y) is not null)
                {
                    setWall(x, y, setCorners(x, y));
                }
            }
        }
    }

    private void setWall(int x, int y, Tile wallTile)
    {
        Vector3Int wallPosition = new Vector3Int(x, y, 0);
        gridHandler[x, y] = RoomsLevelGenerator.GridEnum.WALL;
        wallTileMap.SetTile(wallPosition, wallTile);
    }
    private Tile setTile(int x, int y)
    {
        bool Up = IsInsideGridFloor(x, y + 1);
        bool Down = IsInsideGridFloor(x, y - 1);
        bool Right = IsInsideGridFloor(x + 1, y);
        bool Left  = IsInsideGridFloor(x - 1, y);
        
        if (Up && Left)    
            return LeftUpCorners;
        if (Up && Right)   
            return RightUpCorners;
        if (Down && Left)  
            return LeftDownCorners;
        if (Down && Right) 
            return RightDownCorners;
        
        if (Up && Down)    
            return UpDownWall;
        if (Left && Right) 
            return SideWall;
        
        if (Up || Down)    
            return UpDownWall;
        if (Left || Right) 
            return SideWall;

        return null;
    }
    
    private Tile setCorners(int x, int y)
    {
        bool LeftUp = IsInsideGridFloor(x-1, y + 1);
        bool RigthUp = IsInsideGridFloor(x+1, y + 1);
        bool LeftDown = IsInsideGridFloor(x - 1, y - 1);
        bool RigthDown  = IsInsideGridFloor(x + 1, y - 1);
        bool[] values = { LeftUp,RigthUp, LeftDown, RigthDown };
        int trueCount = values.Count(v => v == true);
        
        if (LeftUp && trueCount == 1)    
            return RightDownCorners;
        if (RigthUp && trueCount == 1)   
            return LeftDownCorners;
        if (LeftDown && trueCount == 1)  
            return RightUpCorners;
        if (RigthDown && trueCount == 1) 
            return LeftUpCorners;

        return null;
    }
    private bool IsInsideGridFloor(int x, int y)
    {
        return x >= 0 && y >= 0 && x < gridHandler.GetLength(0) && y < gridHandler.GetLength(1) && gridHandler[x, y] == RoomsLevelGenerator.GridEnum.FLOOR;
    }
}
