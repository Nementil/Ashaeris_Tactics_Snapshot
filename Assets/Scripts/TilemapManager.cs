using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapManager : MonoBehaviour
{
    [SerializeField] private Tilemap groundMap,unitMap;
    [SerializeField] private int levelIndex;
    [SerializeField] private GameObject Grid;
    public void SaveMap()
    {
        var newlevel = ScriptableObject.CreateInstance<SO_MapLevel>();

        newlevel.levelIndex = levelIndex;
        newlevel.name = $"level{levelIndex}";

        foreach (var tilemap in Grid.GetComponentsInChildren<Tilemap>())
        {
            newlevel.TilemapsList.Add(tilemap);
           
        }
        
        newlevel.GroundTiles = GetTilesFromMap(groundMap).ToList();
        newlevel.UnitTiles = GetTilesFromMap(unitMap).ToList();

        //ScriptableObjectUtility.SaveLevelFile(newlevel);

        IEnumerable<SaveTile>GetTilesFromMap(Tilemap map)
        {
            foreach (var pos in map.cellBounds.allPositionsWithin)
            {
                if(map.HasTile(pos))
                {
                    var levelTile = map.GetTile<LevelTile>(pos);
                    yield return new SaveTile(){
                        Position=pos,
                        Tile=levelTile
                    };
                }
            }
        }
    }
    public void ClearMap()
    {
        var maps = FindObjectsOfType<Tilemap>();
        foreach (var tilemap in maps)
        {
            tilemap.ClearAllTiles();
        }
    }
    public void LoadMap()
    {
        var level= Resources.Load<SO_MapLevel>($"Levels/Level {levelIndex}");
        if(level == null)
        {
            Debug.LogError($"Level {levelIndex} does not exist");
            return;
        }
        ClearMap();
        foreach (var savedTile in level.GroundTiles)
        {
            //16:20
        }
    }

}
#if UNITY_EDITOR
public static class ScriptableObjectUtility
{
    public static void SaveLevelFile(SO_MapLevel level)
    {
        AssetDatabase.CreateAsset(level,$"Assets/Resources/Levels/{level.name}.asset");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

    }
}
#endif