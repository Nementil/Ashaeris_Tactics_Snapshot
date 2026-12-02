using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName ="New Level Tile",menuName ="2D/Tiles/Level Tile")]
public class LevelTile : Tile
{
    public TileType Type;
}
[Serializable]
public enum TileType
{
    Ground = 0,
    Spawn = 1,
    Player =1000,
    Enemy =1001,
    Enemy2 =1002
}
