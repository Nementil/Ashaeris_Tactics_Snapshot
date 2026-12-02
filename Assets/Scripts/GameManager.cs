using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Cinemachine;
using System;

[System.Serializable] 
public class TeamList 
{
    //Liste representant toutes les teams
    public List<CharacterList> team;
}

[System.Serializable]
public class CharacterList 
{ 
    //Liste representant une team
    public List<SO_Character> characterList=new();
}

// THIS IS A SINGLETON
public class GameManager : MonoBehaviour
{
    public static GameManager _instance;
    public static GameManager Instance => _instance;
    public static event Action<GameState> OnGameStateChanged;
    public static event Action<int> OnTurnChanged;
    public static event Action<int> OnInstantiatedChanged;

    public TeamList teamInstantiated = new(); //Liste des teams instanciés
    public List<GameObject> instantiatedCurrently = new(); //Liste des joueurs instanciés
    public GameState State;
    public int instantiatedIndex = 0;
    public int charactersToInstantiate;
    
    [SerializeField] private CinemachineVirtualCamera battleVirtualCamera;
    [SerializeField] private TeamList teamList = new();
    [SerializeField] private SO_Inputs inputs; //acces au so pour les inputs, au cas ou
    [SerializeField] private GameObject curseur; //Gameobject qui gere la selection dans le jeu
    [SerializeField] private GameObject UIGameEnd;
    public int currentTurn {get;private set;}

    private void Awake() 
    {
        if (_instance !=null && _instance !=this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance=this;
        }
    }

    private void Start()
    {
        currentTurn = 0;
        teamInstantiated.team = new List<CharacterList>();
        MainGameLoop(); //Init
    }
    private void Update() 
    {
        if(State != GameState.InstantiateCharacters)
        {
            battleVirtualCamera.LookAt = instantiatedCurrently[instantiatedIndex].transform;
        }
        if(charactersToInstantiate == instantiatedCurrently.Count && instantiatedCurrently.Count!= 0)
        {
            GameManager.Instance.UpdateGameState(GameState.CharacterMove);
            charactersToInstantiate = 0;
        }
        if(State == GameState.TurnSkipCheck)
        {
            TurnSkipCheck();
        }
        if(State == GameState.GetNextCharacter)
        {
            GetNextCharacter();
        }
        if(State == GameState.CharacterEffect)
        {
            CharacterEffect();
        }
        if(State == GameState.Victory || State == GameState.Lost)
        {
            GameEnd();
        }
        OnInstantiatedChanged?.Invoke(instantiatedCurrently.Count);
    }
    
    private void MainGameLoop()
    {
        UpdateGameState(GameState.InstantiateCharacters);
    }

   /// <summary>
   /// Instantiate Character at the start of a game, iterate each team, then each character in the team
   /// </summary>
   /// <returns></returns>
    public List<SO_Character> InstantiateCharacters()
    {
        if(charactersToInstantiate!=0)
        {
            charactersToInstantiate=0;
        }
        List<SO_Character> list = new ();
        
        for (var i = 0; i < teamList.team.Count; i++)
        {
            teamInstantiated.team.Add(teamList.team[i]);
            for (int j = 0; j < teamList.team[i].characterList.Count; j++)
            {
                var currentTeam = teamList.team[i];
                //currentTeam.characterList[j].isInstantiated=false;
                list.Add(currentTeam.characterList[j]);
                charactersToInstantiate++;
            }
        }
        return list;
    }
    
    public void OnClickCharacterMove()
    {
        if(State!=GameState.InstantiateCharacters)
        {
            GameManager.Instance.UpdateGameState(GameState.CharacterMove);
        }
    }

    public void OnClickCharacterAction()
    {
        if(State!=GameState.InstantiateCharacters)
        {
            GameManager.Instance.UpdateGameState(GameState.CharacterAction);
        }
    }
 
    private bool VictoryCheck()
    {
        List<int> check = new();
        foreach (var item in instantiatedCurrently)
        {
            if(!check.Contains(item.GetComponent<Character>().character_instance.team))
            {
                check.Add(item.GetComponent<Character>().character_instance.team);
                Debug.Log("Team :"+item.GetComponent<Character>().character_instance.team+" OK");
            }
        }
        if(check.Count == 1)
        {
            if(instantiatedCurrently.First().GetComponent<Character>().character_instance.team==1){
                Debug.Log($"La Team 1 a gagné!");
                GameManager.Instance.UpdateGameState(GameState.Victory);   
            }
            else if(instantiatedCurrently.First().GetComponent<Character>().character_instance.team!=1){
                Debug.Log($"Perdu!");
                GameManager.Instance.UpdateGameState(GameState.Lost);   
            }
            return true;
        }
        else
        {
            //Debug.Log("NO WINNERS");
            GameManager.Instance.UpdateGameState(GameState.GetNextCharacter);
            return false;   
        }
    }

    private void GameEnd()
    {
        UIGameEnd.SetActive(true);
        // UIGameEnd.
        if(State== GameState.Victory)
        {
            GameObject text=UIGameEnd.transform.GetChild(0).gameObject;
            text.SetActive(true);
            Time.timeScale = 0;
        }

        if(State== GameState.Lost)
        {
            GameObject text=UIGameEnd.transform.GetChild(1).gameObject;
            text.SetActive(true);
            Time.timeScale = 0;
        }
    }
    
    public void UpdateGameState(GameState newState)
    {
        State=newState;
        switch (State)
        {
            case GameState.InstantiateCharacters:
                Debug.Log($"<color=yellow>InstantiateCharacters</color>");
                break;
            case GameState.CharacterEffect:
                Debug.Log($"<color=yellow>CharacterEffect</color>");
                break;
            case GameState.CharacterMove:
                Debug.Log($"<color=yellow>CharacterMove</color> => {instantiatedCurrently[instantiatedIndex].name}");
                break;

            case GameState.CharacterAction:
                Debug.Log($"<color=yellow>CharacterAction</color> => {instantiatedCurrently[instantiatedIndex].name}");
                break;

            case GameState.GetNextCharacter:
                Debug.Log($"<color=yellow>GetNextCharacter</color>");
                break;

            case GameState.TurnSkipCheck:
                Debug.Log($"<color=yellow>TurnSkipCheck</color>");
                break;

            // case GameState.VictoryCheck:
            //     Debug.Log("<color=yellow>VictoryCheck</color>");
            //     break;

            case GameState.Victory:
                Debug.Log("<color=yellow>Victory</color>");
                break;
            case GameState.Lost:
                Debug.Log("<color=yellow>Lost</color>");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
        }
        OnGameStateChanged?.Invoke(newState);
    }

    public void TurnSkipCheck()
    {
        if(instantiatedCurrently[instantiatedIndex].GetComponent<Character>().character_instance.mouvementpointcurrent<=0 &&
           instantiatedCurrently[instantiatedIndex].GetComponent<Character>().character_instance.actionpointcurrent<=0 )
        {
            Instance.UpdateGameState(GameState.GetNextCharacter);
            return;
        }
        else if(instantiatedCurrently[instantiatedIndex].GetComponent<Character>().character_instance.mouvementpointcurrent>0 &&
                instantiatedCurrently[instantiatedIndex].GetComponent<Character>().character_instance.actionpointcurrent<=0 ) 
        {
            Instance.UpdateGameState(GameState.CharacterMove);
            Debug.Log("Going to Move");
            return;
        } 
    }

    /// <summary>
    /// Applies an ActionBehavior to a character from either/both a effect on the character or the tile he is currently on.
    /// </summary>
    public void CharacterEffect()
    {
        foreach (var gm in instantiatedCurrently)
        {
            var actionBehavior = gm.GetComponent<Character>().actionBehaviorList;
            Debug.Log("CleaningUp");
            if(actionBehavior.Count > 0)
            {
                for (int i = 0; i < actionBehavior.Count; i++)
                {
                    if(actionBehavior[i].timeLeft>0)
                    {
                        gm.GetComponent<Character>().EffectOnCharacter(actionBehavior[i]);
                    }
                    else if(actionBehavior[i].timeLeft <=0)
                    {
                        actionBehavior[i].EffectCleanUp(gm.GetComponent<Character>().character_instance);
                        actionBehavior.RemoveAt(i);
                    }
                }
            }

            if(gm.GetComponent<Character>().currentTile.actionBehaviorList.Count>=1)
            {
                var Tile = gm.GetComponent<Character>().currentTile;
                for (int i=0;i<Tile.actionBehaviorList.Count;i++)
                {   
                    gm.GetComponent<Character>().EffectOnCharacter(Tile.actionBehaviorList[i]);          
                } 
            }
        }
        Instance.UpdateGameState(GameState.CharacterMove);
    }

    /// <summary>
    /// Goes to the next character in the list of instantiated characters in the instance of GameManager. Resets movement,actions of previous character.
    /// </summary>
    public void GetNextCharacter()
    {
        if(State!=GameState.InstantiateCharacters)
        {
            if(VictoryCheck())
            {
                return;
            }
            instantiatedCurrently[instantiatedIndex].GetComponent<Character>().PointsReset();
            instantiatedIndex ++;
            if(instantiatedIndex==instantiatedCurrently.Count) 
            {
                instantiatedIndex=0;
                currentTurn++;
                OnTurnChanged?.Invoke((int)currentTurn);
                Instance.UpdateGameState(GameState.CharacterEffect);
            }
            else
            {
                Instance.UpdateGameState(GameState.CharacterMove);
            }
            Debug.Log(instantiatedCurrently[instantiatedIndex].GetComponent<Character>().ToString());
        }
    }
}

public enum GameState
{
        InstantiateCharacters,
        GetNextCharacter,
        TurnSkipCheck,
        CharacterEffect,
        CharacterMove,
        CharacterAction,
        Victory,
        Lost
}