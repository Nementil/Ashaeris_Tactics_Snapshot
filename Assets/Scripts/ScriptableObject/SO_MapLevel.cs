using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SO_MapLevel : ScriptableObject
{
   public int levelIndex;
   public List<Tilemap> TilemapsList;
   public List<SaveTile> GroundTiles;
   public List<SaveTile> UnitTiles;
}
[Serializable]
 public class SaveTile
 {
    public Vector3Int Position;
    public LevelTile Tile;
 }