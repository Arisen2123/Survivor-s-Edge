using UnityEngine;
using UnityEngine.Tilemaps;

public class FogGenerator : MonoBehaviour
{
    public Tilemap fogTilemap;
    public TileBase fogTile;
    public Tilemap levelTilemap;
    
    private int width;
    private int height;

    private Vector3Int startPosition;

    public void InitFog()
    {
        int offset = 3;
        width = GetComponent<RoomsLevelGenerator>().MapWidth + offset;
        height = GetComponent<RoomsLevelGenerator>().MapHeight + offset;
        startPosition = new Vector3Int((int)levelTilemap.transform.position.x-offset, (int)levelTilemap.transform.position.y-offset, 0);
        GenerateFog();
    }

    void GenerateFog()
    {
        BoundsInt bounds = new BoundsInt(
            startPosition,
            new Vector3Int(width, height, 1)
        );

        TileBase[] tiles = new TileBase[width * height];

        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i] = fogTile;
        }

        fogTilemap.SetTilesBlock(bounds, tiles);
    }
}