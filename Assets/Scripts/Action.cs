using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class Action : MonoBehaviour
{
    public MouseController mouseController;
    public List<Highlight> positionList=new();//shape de l'attaque
    public List<Highlight> rangeAction=new();// range maximum de l'attaque
    public Color colorActionZone;
    public Color colorActionRange;
    public GameState gameState;

    public int[,] GridAction { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }

    [SerializeField] private SO_Inputs inputs;

    private SO_Actions so_action;
    private RangeFinder rangeFinder = new();
    private Highlight ground ;
    private int[,] array;
    private List<Highlight> actionLineOfSight;
    private List<Highlight> validHightlight;
    private bool click;

    public void OnValueChangedGround(Highlight _ground)
    {
        ground = _ground;
    }

    private void OnGameStateChanged(GameState state)
    {
        gameState=state;
    }
    private void OnInputClicked(bool clickLeft)
    {
        click = clickLeft;
    }

    void Start() 
    {
        mouseController=GetComponent<MouseController>();
        mouseController.ActionGround += OnValueChangedGround;
        GameManager.OnGameStateChanged += OnGameStateChanged;
        InputManager.OnMouseClicked += OnInputClicked;
    }

    private void OnDisable() 
    {
        mouseController.ActionGround -= OnValueChangedGround;
        GameManager.OnGameStateChanged -= OnGameStateChanged;
    }

    private void Update() 
    {
        if(click)Debug.Log("Event Click");
        if(inputs.clickLeft)Debug.Log("SO Click");
        if(gameState != GameState.CharacterAction)
        {   
            if(rangeAction.Count>1)
            {
                ActionCleanUp(rangeAction);
                rangeAction=new();
            }
            if(positionList.Count>1)
            {
                ActionCleanUp(positionList);
                positionList=new();
            }
        }

        if(gameState == GameState.CharacterAction)
        {
            GameObject gm = GameManager.Instance.instantiatedCurrently[GameManager.Instance.instantiatedIndex];
            so_action = gm.GetComponent<Character>().character_instance.action;

            if(gm.GetComponent<Character>().character_instance.actionpointcurrent == 0)
            {
                GameManager.Instance.UpdateGameState(GameState.TurnSkipCheck); 
            }

            ActionCleanUp(rangeAction);//clean up si SO_Action Change
            actionLineOfSight = ActionLineOfSight(gm,so_action); //highlights de cases visibles
            rangeAction = rangeFinder.GetTilesInRange(MapManager.Instance.map[gm.GetComponent<Character>().character_instance.tilePosition],so_action.actionRange); //highlights des casses à portées
            IEnumerable<Highlight> rangeActionList = rangeAction.Where(rangeAction => actionLineOfSight.Contains(rangeAction));
            rangeAction = rangeActionList.ToList<Highlight>();
            if(so_action.isSelfTargetable)
            {
                rangeAction.Add(MapManager.Instance.map[gm.GetComponent<Character>().character_instance.tilePosition]);
            }

            ActionGridPlacer(so_action);

            if(ground)
            {
                if(!EventSystem.current.IsPointerOverGameObject())
                {
                    if(inputs.clickLeft && rangeAction.Contains(ground))
                    {
                        Debug.Log("gm is null="+ gm==null );
                        if(gm.GetComponent<Character>().character_instance.actionpointcurrent-so_action.actionPointCost >= 0) //Check si Action trop couteuse
                        {
                            Debug.Log($"<color=red>{gm.name}</color> IS ACTIVE");
                            ActionCharacterExecute(gm);
                            //GameManager.Instance.UpdateGameState(GameState.CharacterMove);   
                        }
                        
                        else if(gm.GetComponent<Character>().character_instance.actionpointcurrent == 0)
                        {
                            ActionCleanUp(rangeAction);
                            ActionCleanUp(positionList);
                            GameManager.Instance.UpdateGameState(GameState.TurnSkipCheck);
                        }

                        // else if(gm.GetComponent<Character>().character.characterCurrentActionPoints-so_action.actionPointCost < 0)
                        // {
                            
                        //     //GameManager.Instance.UpdateGameState(GameState.CharacterMove);
                        // }
                    }
                    if(positionList.Count > 1)
                    {
                        ActionUpdateSelection(positionList);
                    }
                }
            }
        }
    }

    private void ActionUpdateSelection(List<Highlight> positionListToUpdate)
    {
        foreach (var item in positionListToUpdate)
        {
            item.Show(colorActionZone);   
        }
    }

    private void ActionCleanUp(List<Highlight> positionListToUpdate)
    {
        foreach (var item in positionListToUpdate)
        {
            item.Hide();   
        }
    }

    private void ActionCharacterExecute(GameObject gm)
    {   
        gm.GetComponent<Character>().character_instance.actionpointcurrent -= so_action.actionPointCost;
        if(so_action.actionPrefab!=null)
        {
            var temp = gm.transform.rotation;
            gm.transform.LookAt(positionList[0].transform);
            //Debug.Log($"player current position: {gm.transform.position}");
            Instantiate(so_action.actionPrefab,gm.transform.position+new Vector3 (1,1,0),gm.transform.rotation);
            Debug.Log("Instantiated projectile");
            gm.transform.rotation=temp;
        }

        foreach (var item in positionList)
        {
            //for tiles
            if(so_action.so_actionBehavior!=null)
            {
                if(so_action.so_actionBehavior.actionBehaviorOnGround && !item.actionBehaviorList.Contains(new ActionBehavior(so_action.so_actionBehavior)))
                {
                    item.actionBehaviorList.Add(new ActionBehavior(so_action.so_actionBehavior));
                    //Debug.Log($"Last Behavior {item.actionBehaviorList.Last().actionBehaviorName} is located at {item.gameObject.transform.position}");
                    
                    item.VFXOnTile(item.actionBehaviorList.Last());   
                }
            }

            //for chararcters
            if(item.characterOnTile)
            {
                var damageDealt = Damage.DamageActionCalculator(gm.GetComponent<Character>().character_instance,so_action,item.characterOnTile.GetComponent<Character>().character_instance);

                //Inflict damage
                if(item.characterOnTile.GetComponent<Character>().character_instance.team != gm.GetComponent<Character>().character_instance.team)//if team of caster is different as target
                {
                    //gm.transform.LookAt(item.characterOnTile.transform.position);
                    // if(so_action.actionPrefab!=null)
                    // {
                    //     var temp = gm.transform.rotation;
                    //     gm.transform.LookAt(item.transform);
                    //     Debug.Log($"player current position: {gm.transform.position}");
                    //     Instantiate(so_action.actionPrefab,gm.transform.position+new Vector3 (0,1,0),gm.transform.rotation);
                    //     Debug.Log("Instantiated projectile");
                    //     gm.transform.rotation=temp;
                    // }

                    item.characterOnTile.GetComponent<Character>().character_instance.hpcurrent -= damageDealt;
                    //Method to show damage
                    item.characterOnTile.GetComponent<Character>().InstantiateFloatingDamage(damageDealt);

                    //gm.transform.rotation=Quaternion.identity;
                    
                }
                else if (so_action.isSelfTargetable) //Si SelfT, ignore team applique degats partout
                {
                    item.characterOnTile.GetComponent<Character>().character_instance.hpcurrent -= damageDealt;

                }

                if(so_action.so_actionBehavior!=null)
                {
                    //item.characterOnTile.GetComponent<Character>().actionBehaviorList.Add(so_action.so_actionBehavior);
                    item.characterOnTile.GetComponent<Character>().actionBehaviorList.Add(new ActionBehavior(so_action.so_actionBehavior));
                } 
            }
        }
    }

    /// <summary>
    /// Extract the array of strings in so_action.actionShape to convert it to a list of position assigne in the grid.
    /// </summary>
    /// <param name="so_action"></param>
    private void ActionGridPlacer(SO_Actions so_action)
    {
        array=ActionParser(so_action);
        Highlight position = ground;
            
        if(positionList.Count > 1)
        {
            foreach (var item in positionList)
            {
                item.Hide();
            }
        }

        positionList = new List<Highlight>{position};
        if (ground != null)
        {
            if(rangeAction.Contains(ground))
            {
                for (int i = 0; i < array.GetLength(0); i++) 
                { 
                    for (int j = 0; j < array.GetLength(1); j++) 
                    { 
                        if(array[i,j] == 2)
                        {
                            for (var z_var = -1; z_var < 2; z_var++) // 1 de difference de hauteur
                            {
                                var positionGameGrid=new Vector3Int(position.gridLocation.x - (i-X) + 1,position.gridLocation.y - (j-Y) + 1 ,z_var);
                                if(MapManager.Instance.map.ContainsKey((positionGameGrid)))
                                {
                                    positionList.Add(MapManager.Instance.map[positionGameGrid]);  
                                }
                            }
                        }
                    } 
                }
            }
        }
        //UpdateSelection(positionList);
        foreach (var item in rangeAction)
        {
            if(!positionList.Contains(item))
            {
                item.Hide();
                item.Show(colorActionRange);
            }
        }
        Debug.Log($"Size of List of position {positionList.Count}");
    }
      
    private List<Highlight> ActionLineOfSight(GameObject gm,SO_Actions so_action)
    {
        validHightlight=new();
        for (int angle_vertical = -90; angle_vertical < 90; angle_vertical+=30)
        { 
            for (int angle_horizontal = 0; angle_horizontal < 360; angle_horizontal += 5)
            {
                Vector3 direction = Quaternion.Euler(angle_vertical,angle_horizontal, 0) * transform.up;
                Ray ray = new(gm.transform.position+new Vector3(0,0.5f,0), direction);
                RaycastHit[] hit = Physics.RaycastAll(ray.origin, direction,so_action.actionRange);
                Array.Sort(hit, (RaycastHit x, RaycastHit y) => x.distance.CompareTo(y.distance));
                for (var i = 0; i < hit.Length; i++)
                {
                    //Debug.Log("Hit at "+i+" is "+hit[i].collider.gameObject.name);
                    if(hit[i].collider.gameObject.CompareTag("Obstacle"))
                    {
                        Debug.DrawRay(ray.origin, ray.direction*hit[i].distance, Color.red,3f);
                        break;
                    }

                    else if (hit[i].collider.gameObject.CompareTag("Target")) //is a targetting
                    {
                        if(!validHightlight.Contains(hit[i].collider.transform.parent.GetComponent<Highlight>()))//duplicata check
                        {
                            validHightlight.Add(hit[i].collider.transform.parent.GetComponent<Highlight>());
                        }
                    }
                    
                }

            }
        }
        return validHightlight;
    }

    private int[,] ActionParser(SO_Actions actionTest)//cout de calcul lourd, simplifie
    {
        GridAction = new int[actionTest.actionShape[0].Length,actionTest.actionShape.Length];
        for (int i = 0; i < GridAction.GetLength(1); i++)
        {
            char[] chars =actionTest.actionShape[i].ToCharArray();
            for (int j = 0; j < chars.Length; j++)
            {
                GridAction[j,i] = (int)char.GetNumericValue(chars[j]);
                if(chars[j] == 1)
                {
                    X=i;
                    Y=j;
                } // douteux, mais ok
            } 
        }
        
        for (int j = 0; j < GridAction.GetLength(1); j++)
        {
            int[] column = new int[GridAction.GetLength(0)];
            for (int i = 0; i < GridAction.GetLength(0); i++)
            {
                column[i] = GridAction[i, j];
            }
            Array.Reverse(column);
            for (int i = 0; i < GridAction.GetLength(0); i++)
            {
                GridAction[i, j] = column[i];
            }
        }
        return GridAction;
    }
}
