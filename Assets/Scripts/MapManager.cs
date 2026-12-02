using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
 
public class MapManager : MonoBehaviour
{
    private static MapManager _instance;
    public static MapManager Instance {get {return _instance;}}
    public Tilemap[] tileMap;
    public Highlight highlightQuadPrefab;
    public GameObject quadContainer; // Position relative des cases utilisables
    public Dictionary<Vector3Int,Highlight> map; //Relation grid <=> objet utilisable
    private void Awake() 
    {
        if(_instance !=null && _instance !=this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance=this;
        }
        tileMap = GetComponentsInChildren<Tilemap>();
        
    }
    void Start()
    {
        map=new Dictionary<Vector3Int, Highlight>();
        var counter=0;
        for (int i = 0; i<tileMap.Length ;i++)//i=>Ground [i+1]
        {
            BoundsInt bounds =tileMap[i].cellBounds;   
            for (int y = bounds.min.y; y<bounds.max.y  ; y++)
            {
                for (int x = bounds.min.x; x<bounds.max.x  ; x++)
                {
                    var tileLocation =new Vector3Int(x,y,i);
                    var tileLocationRectified=new Vector3Int(tileLocation.x,tileLocation.y,0);//Grid sont separés, doit simuler 2 grid, calculer z dans le world
                    var tileKey= new Vector3Int(x,y,i);                   
                    if(tileMap[i].HasTile(tileLocationRectified) && !map.ContainsKey(tileLocation))//origine
                    {
                        var highlightTile= Instantiate(highlightQuadPrefab,quadContainer.transform);
                        
                        RuleTile test = tileMap[i].GetTile(tileLocationRectified) as RuleTile;
                        //Debug.Log(test.m_DefaultGameObject.name);
                        if(test.m_DefaultGameObject.name=="Spawn")
                        {
                            highlightTile.spawnTeam=1;
                            //highlightTile.spawnTeamRange=10;
                        }
                            
                        var cellWorldPosition= tileMap[i].GetCellCenterWorld(tileLocation);
                        highlightTile.transform.position=new Vector3(cellWorldPosition.x,cellWorldPosition.y+0.51f,cellWorldPosition.z);
                        highlightTile.gridLocation=tileLocation;
                        map.Add(tileKey,highlightTile);

                        List<Highlight> heightList=new();
                        for (int height = 0; height<tileMap.Length ;height++)//i=>Ground [i]
                        {
                            if(map.ContainsKey(new Vector3Int(tileLocation.x,tileLocation.y,height)))
                            {
                                heightList.Add(map[new Vector3Int(tileLocation.x,tileLocation.y,height)]);
                            }
                        }
                        if(heightList.Count>1)
                        {
                            for (var indexHeightList = 0; indexHeightList < heightList.Count; indexHeightList++)
                            {
                                if(tileLocationRectified==heightList[indexHeightList].gridLocation)
                                {
                                    heightList[indexHeightList].GetComponent<Highlight>().gameObject.SetActive(false);
                                    heightList[indexHeightList].GetComponent<Highlight>().isBlocked=true;
                                }
                                
                            }
                        }

                        if(tileMap[i])//rajoute name==spawner ++++++++++++++++++++++++++++
                        counter++;
                    }
                }
            }
        }
        Debug.Log($"Nombre de bloc detectés: {counter}");
    }

    public List<Highlight> GetNeighbourTiles(Highlight currentOverlay,List<Highlight> searchableTiles)
    {
        var map =MapManager.Instance.map;
        List<Highlight> neighbours =new();
        
        Dictionary<Vector3Int,Highlight>tileToSearch=new();
        if(searchableTiles.Count>0)
        {
            foreach (var item in searchableTiles)
            {
                tileToSearch.Add(item.gridLocation,item);
            }
        }
        else
        {
            tileToSearch = map;
        }
        for (var z_var = -1; z_var < 2; z_var++) // -1 à 1 => 1 de hauteur de saut [-2;2]=>2 etc... 
        {
           //Top
            Vector3Int locationToCheck = new(
                currentOverlay.gridLocation.x,
                currentOverlay.gridLocation.y + 1,
                currentOverlay.gridLocation.z+z_var);
            if (tileToSearch.ContainsKey(locationToCheck)&& Mathf.Abs(currentOverlay.gridLocation.z - tileToSearch[locationToCheck].gridLocation.z)<=1)
            {
                neighbours.Add(map[locationToCheck]);
            }

            //Left
            locationToCheck = new Vector3Int(
                currentOverlay.gridLocation.x - 1,
                currentOverlay.gridLocation.y,
                currentOverlay.gridLocation.z+z_var);
            if (tileToSearch.ContainsKey(locationToCheck)&& Mathf.Abs(currentOverlay.gridLocation.z - tileToSearch[locationToCheck].gridLocation.z)<=1)
            {
                neighbours.Add(map[locationToCheck]);
            }

            //Right
            locationToCheck = new Vector3Int(
                currentOverlay.gridLocation.x + 1,
                currentOverlay.gridLocation.y,
                currentOverlay.gridLocation.z+z_var);
            if (tileToSearch.ContainsKey(locationToCheck)&& Mathf.Abs(currentOverlay.gridLocation.z - tileToSearch[locationToCheck].gridLocation.z)<=1)
            {
                neighbours.Add(map[locationToCheck]);
            }

            //Bottom
            locationToCheck = new Vector3Int(
                currentOverlay.gridLocation.x,
                currentOverlay.gridLocation.y - 1,
                currentOverlay.gridLocation.z+z_var);
            if (tileToSearch.ContainsKey(locationToCheck)&& Mathf.Abs(currentOverlay.gridLocation.z - tileToSearch[locationToCheck].gridLocation.z)<=1)
            {
                neighbours.Add(map[locationToCheck]);
            } 
        }

        return neighbours;
    }
}
