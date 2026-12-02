using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

public class MouseController : MonoBehaviour
{
    RaycastHit? focusedTileHit;//Raycast de la case visée
    public event Action<Highlight> ActionGround; //event
    public bool ValidTileSelected;
    public GameState gameState;

    [SerializeField] private SO_Inputs inputs;
    [SerializeField] private GameObject characterContainer; //Ou tout les characters sur la map sont stockés
    
    private int indexToInstantiate=0;
    private Highlight ground; //Tile visée utilisable
    private List<SO_Character> listToInstantiate;    
    private void OnGameStateChanged(GameState state)
    {
        gameState = state;
    }

    private void Awake() 
    {
        GameManager.OnGameStateChanged += OnGameStateChanged;
    }
    private void Update()
    {
        //Debug.Log("UI ?: "+EventSystem.current.IsPointerOverGameObject());
        if(!EventSystem.current.IsPointerOverGameObject())
        {
            focusedTileHit = GetFocusedOnTile(); //Valeur de la case visée 
        }

        if(gameState==GameState.InstantiateCharacters)
        {
            if(ground!=null && ground.isBlocked==false && inputs.clickLeft && ground.spawnTeam==1)
            {
                listToInstantiate??=GameManager.Instance.InstantiateCharacters();
                if(!MapManager.Instance.map[ground.gridLocation].isBlocked && indexToInstantiate<listToInstantiate.Count)
                {
                    InstantiateCharacter(listToInstantiate[indexToInstantiate]);
                    indexToInstantiate++;   
                }  
            }
        }   
    }
    
    private void LateUpdate()
    {
        HighlightTile();
        ActionGround?.Invoke(ground);
    }
    
    private void HighlightTile() // Si la case est valide, mettre un "Highlight" au dessus
    {
        if(focusedTileHit.HasValue && focusedTileHit.Value.collider.gameObject.CompareTag("Ground"))
        {
            gameObject.GetComponent<MeshRenderer>().enabled=true;
            ground = focusedTileHit.Value.collider.gameObject.GetComponent<Highlight>();
            gameObject.transform.position=ground.transform.position+new Vector3(0, 0.01f,0);
        }
        else
        {
            ground=null;
            gameObject.GetComponent<MeshRenderer>().enabled=false;
        }
    
    }

    public void InstantiateCharacter(SO_Character so_character)
    {
        GameObject gm = Instantiate(so_character.characterPrefab, ground.transform.position + new Vector3(0, (float)0.01f, 0), Quaternion.identity);
        gm.GetComponent<Character>().character_instance = new CharacterStat(so_character);
        gm.GetComponent<Character>().transform.SetParent(characterContainer.transform); //Dans la boite à Character
        gm.GetComponent<Character>().so_character = so_character;//Assigne le so au gm
        GameManager.Instance.instantiatedCurrently.Add(gm); //Liste des characters
        gm.GetComponent<Character>().character_instance.isInstantiated = true; //Check interne
        gm.GetComponent<Character>().character_instance.tilePosition = ground.gridLocation; //Position interne
        GetComponent<Move>().PositionCharacterOnTile(ground,gm.GetComponent<Character>().character_instance,gm);
        gm.GetComponent<Character>().currentTile = ground;
        gm.GetComponent<Character>().currentTile.characterOnTile = gm;
        gm.GetComponent<Character>().currentTile.isBlocked = true;     
    }

    public RaycastHit ? GetFocusedOnTile() //raycast pour l'object en surface
    {
        //À Yoan du futur: tu vas avoir des problemes ici ++
        Ray mousePos = Camera.main.ScreenPointToRay(inputs.mousePos);
        RaycastHit[] hits= Physics.RaycastAll(mousePos);
        
        IEnumerable<RaycastHit> hitList = hits.Where(hits=>hits.collider.CompareTag("Ground"));
        hits = hitList.ToArray();
        if(hits.Length>0)
        {  
            Array.Sort(hits, (RaycastHit x, RaycastHit y) => x.distance.CompareTo(y.distance));
            
            return hits.First();
        }
        return null;
       
    }

}
