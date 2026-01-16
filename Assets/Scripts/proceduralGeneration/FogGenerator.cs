using UnityEngine;
using UnityEngine.Tilemaps;

public class FogGenerator : MonoBehaviour
{
    public Tilemap fogTilemap;
    public TileBase fogTile;

    public int width = 32;
    public int height = 32;

    public Vector3Int startPosition = Vector3Int.zero;
    // public Transform pointer;

    void Start()
    {
    //     pointer.transform.position = startPosition;
        GenerateFloorFast();
    }

    void GenerateFloorFast()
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