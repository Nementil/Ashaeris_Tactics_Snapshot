using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class Highlight : MonoBehaviour
{
    public int G{get;set;}
    public int H{get;set;}
    public int F {get{return G+H;}}
    public bool isBlocked;
    public Highlight previous;
    public Vector3Int gridLocation;
    public GameObject characterOnTile;
    public int spawnTeam;
    public int spawnTeamRange;
    public int currentTurn;
    public Material material;
    [SerializeField] public List<ActionBehavior> actionBehaviorList;
    [SerializeField] public Dictionary<string,GameObject> activeVFX;

    private void OnTurnChanged(int turn)
    {
        currentTurn=turn;
        if(actionBehaviorList.Count>=1)
        {
            for(int i=0 ;i<actionBehaviorList.Count ;i++)
            {
                if(activeVFX.ContainsKey(actionBehaviorList[i].actionBehaviorName))
                {
                    if(actionBehaviorList[i].timeLeft<=0)
                    {
                        Destroy(activeVFX[actionBehaviorList[i].actionBehaviorName]);
                        activeVFX.Remove(actionBehaviorList[i].actionBehaviorName);
                        actionBehaviorList.RemoveAt(i);
                    }
                }
            }
        }
    }

    private void Start() 
    {
        GameManager.OnTurnChanged += OnTurnChanged;
        activeVFX = new Dictionary<string, GameObject>();
        actionBehaviorList = new List<ActionBehavior> ();
    }
    private void OnDisable() 
    {
        GameManager.OnTurnChanged -= OnTurnChanged;
    }

    public void Show()
    {
        gameObject.GetComponent<MeshRenderer>().material.color=new Color (0,0,0,0.7f);
    }

    public void Show(Color color)
    {
        gameObject.GetComponent<MeshRenderer>().material.color=color;
    }
    
    public void Hide()
    {
        gameObject.GetComponent<MeshRenderer>().material=material;
    }
    
    public void VFXOnTile(ActionBehavior behavior)
    {
        if(activeVFX!=null)
        {
            foreach (var item in activeVFX)
            {
                if(item.Key==behavior.actionBehaviorName)
                {
                    Destroy(item.Value);
                    activeVFX.Remove(item.Key);
                    break;
                }
            }
            activeVFX.Add(behavior.actionBehaviorName, Instantiate(behavior.behaviorVFX, transform.position, UnityEngine.Quaternion.Euler(-90f, 0f, 0f)));
        }
            //Debug.Log($"{behavior.behaviorVFX.name}");

        
    }

}
