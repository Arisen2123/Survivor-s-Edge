using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class MiniMapFogRemover : MonoBehaviour
{
    public Tilemap fogTilemap;
    public int revealRadius = 3;

    //public TileBase mid;

    private HashSet<Vector3Int> discovered = new HashSet<Vector3Int>();

    void LateUpdate()
    {
        var fow = GameObject.Find("FogOfWar");
        if (fow == null) return;
        
        fogTilemap = fow.GetComponent<Tilemap>();
        if (fogTilemap is null) return;
        fogRemover();
    }

    void fogRemover()
    {
        Vector3Int playerCell = fogTilemap.WorldToCell(transform.position);
        
        for (int x = -revealRadius; x <= revealRadius; x++)
        {
            for (int y = -revealRadius; y <= revealRadius; y++)
            {
                Vector3Int cell = new Vector3Int(playerCell.x + x, playerCell.y + y, 0);

                int dist = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
                
                if (dist < revealRadius)
                {
                    fogTilemap.SetTile(cell, null);
                    discovered.Add(cell);
                }
                else if (!discovered.Contains(cell))
                {
                    fogTilemap.SetTile(cell, null);
                }
            }
        }
    }
}
