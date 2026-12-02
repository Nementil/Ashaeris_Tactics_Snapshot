using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.EventSystems;

public class Move : MonoBehaviour
{
    public MouseController mouseController;
    public GameState gameState;
    

    [SerializeField] SO_Inputs inputs;

    [SerializeField] private Highlight ground;
    private Pathfinder pathfinder; 
    private List<Highlight> path = new();
    private RangeFinder rangeFinder = new();
    private List<Highlight> inRangeTile = new();
    private bool clickReset=false;
    bool moveFinished=true;

    //private bool containGround=false;

    private void OnValueChangedGround(Highlight _ground)
    {
            ground =_ground;   
    }

    private void OnGameStateChanged(GameState state)
    {
        //Debug.Log("State Changing to " + state);
        gameState = state;
    }
    private void Start() 
    {
        pathfinder = new Pathfinder();
        ground = null;
        mouseController.ActionGround += OnValueChangedGround;
        GameManager.OnGameStateChanged += OnGameStateChanged;
    }

    private void OnDisable() 
    {
        mouseController.ActionGround -= OnValueChangedGround;
        GameManager.OnGameStateChanged -= OnGameStateChanged;
    }

    private void Update() 
    {
        if(gameState==GameState.CharacterMove)
        {
            if(!clickReset)
            {
                inputs.clickLeft=false;
                clickReset=true;
            }
            //Debug.Log($"{GameManager.Instance.instantiatedCurrently[GameManager.Instance.instantiatedIndex].name} => IN PLAY");
            GameObject gm = GameManager.Instance.instantiatedCurrently[GameManager.Instance.instantiatedIndex];
            CharacterStat character = gm.GetComponent<Character>().character_instance;
            if(gm.GetComponent<Character>().character_instance.mouvementpointcurrent>0){
                inRangeTile = GetInRangeTiles(gm.GetComponent<Character>().character_instance);
                if(moveFinished)ShowInRangeTiles(inRangeTile,character);
                if(!EventSystem.current.IsPointerOverGameObject())
                {
                    if(ground != null && !ground.isBlocked && inputs.clickLeft && inRangeTile.Contains(ground)&& moveFinished)
                    {
                        moveFinished=false;
                        MoveCleanUp();
                        StartCoroutine(CharacterMove(gm));
                    }
                }
                if(gm.GetComponent<Character>().character_instance.mouvementpointcurrent==0)
                {
                    GameManager.Instance.UpdateGameState(GameState.TurnSkipCheck);
                }
            }
        }
        if(gameState!=GameState.CharacterMove)
        {
            if(clickReset)
            {
                clickReset=false;
            }
            if(inRangeTile!=null)
            {
                MoveCleanUp();
            }
        }
    }

    public void PositionCharacterOnTile(Highlight tile, CharacterStat character,GameObject gm) // Force position du GM + Info du SO
    {
        gm.transform.position=new Vector3(tile.transform.position.x,tile.transform.position.y,tile.transform.position.z);
        character.tilePosition=tile.gridLocation;
    }

    private void MoveCleanUp()
    {
        foreach (var item in inRangeTile)
        {
            item.Hide();
        }
    }

    // Si Click + Tile Valide=>chemin du character vers tile 
    IEnumerator CharacterMove(GameObject gm) //METHOD OF ENTRY
    {
        //SO_Character so_character = gm.GetComponent<Character>().so_character;
        CharacterStat character= gm.GetComponent<Character>().character_instance;
        if(MapManager.Instance.map.ContainsKey((character.tilePosition)))
        {
            MapManager.Instance.map[character.tilePosition].isBlocked = false;
        }

        //Si character instantié, trouver les chemins possibles !!! SI tu modifie les inputs tu est desync avec les clés du dictionnaire         
        path = pathfinder.FindPath(MapManager.Instance.map[character.tilePosition],ground,inRangeTile);
        
        gm.GetComponent<Character>().currentTile.isBlocked=false;
        gm.GetComponent<Character>().currentTile.characterOnTile=null;

        gm.GetComponent<Character>().character_instance.mouvementpointcurrent-=path.Count;
        yield return StartCoroutine(MoveAlongPath(path,gm));
        moveFinished=true;
        
        gm.GetComponent<Character>().currentTile.isBlocked=true;
        gm.GetComponent<Character>().currentTile.characterOnTile=gm;

        //if(gm.GetComponent<Character>().character.characterCurrentMouvementPoints>0)GameManager.Instance.UpdateGameState(GameState.CharacterMove); 
        //else GameManager.Instance.UpdateGameState(GameState.CharacterAction);      
    }

    private List<Highlight> GetInRangeTiles(CharacterStat character) //Highlight les cases à portée du character (voir SO)
    {
        foreach (var item in inRangeTile)
        {
            item.Hide();
        }
        
        inRangeTile = rangeFinder.GetTilesInRange(MapManager.Instance.map[character.tilePosition],character.mouvementpointcurrent);
        
        return inRangeTile;
    }

    private void ShowInRangeTiles(List<Highlight> inRangeTiles,CharacterStat character)
    {
        foreach (var item in inRangeTile)
        {
            if(!item.isBlocked)item.Show();
            if(pathfinder.FindPath(MapManager.Instance.map[character.tilePosition],item,inRangeTile).Count==0)item.Hide(); //Particularité: les tiles de depart sont "bypassable"
        }
    }

    public IEnumerator MoveAlongPath(List<Highlight> path,GameObject gm) //Mouvement Towards par frame par case
    {
        MoveCleanUp();
        while (path.Count>0)
        {
            float count=0;
            float duration = 0.5f;//temps pour faire 1 case en secondes
            var originalPosition=gm.transform.position;

            while (count<duration){
                count += Time.deltaTime;
                float time = 0f;
                var departPosition = gm.transform.position;//moving posityion of gm
                var targetPosition = path[0].transform.position;
                if(targetPosition.y != departPosition.y)//xz lateral, y hauteur
                {
                    time = Vector3.Distance(originalPosition ,targetPosition)/(duration-count)* Time.deltaTime;
                    if(Mathf.Abs(departPosition.x-targetPosition.x)>Mathf.Abs(originalPosition.x-targetPosition.x)/2 ||
                       Mathf.Abs(departPosition.z-targetPosition.z)>Mathf.Abs(originalPosition.z-targetPosition.z)/2)
                    {
                        gm.transform.position = Vector3.MoveTowards(departPosition ,(departPosition + new Vector3(targetPosition.x,departPosition.y,targetPosition.z))/2,time);
                        //Debug.Log($"<color=red> XZ Movement \n Threshold: {Mathf.Abs(departPosition.x-targetPosition.x)/2} </color>");
                    }

                    else
                    {
                        gm.transform.position = Vector3.MoveTowards(gm.transform.position ,new Vector3(departPosition.x,targetPosition.y,departPosition.z),time);
                        //Debug.Log($"<color=blue> Y Movement \n Threshold: {Mathf.Abs(departPosition.x-targetPosition.x)/2} </color>");
                    }
                }

                else 
                {
                    //Debug.Log($"<color=green>Threshold: {Mathf.Abs(departPosition.x-targetPosition.x)/2} </color>");
                    time = Vector3.Distance(originalPosition ,path[0].transform.position)/(duration-count)* Time.deltaTime;
                    gm.transform.position = Vector3.MoveTowards(gm.transform.position ,targetPosition,time);
                }

                yield return null;
                if (Vector3.Distance(departPosition,path[0].transform.position)<=0.01f)
                {
                    PositionCharacterOnTile(path[0],gm.GetComponent<Character>().character_instance,gm);
                    gm.GetComponent<Character>().currentTile=path[0];
                    if (gm.GetComponent<Character>().currentTile.actionBehaviorList.Count>0)
                    {
                        foreach (var item in gm.GetComponent<Character>().currentTile.actionBehaviorList)
                        {
                            if(!gm.GetComponent<Character>().actionBehaviorList.Contains(item))
                            {
                                gm.GetComponent<Character>().actionBehaviorList.Add(item);
                            }
                                
                            gm.GetComponent<Character>().EffectOnCharacter(item);
                        } 
                    }
                    path.RemoveAt(0);
                    break;
                }
            }
        }
    }
}
