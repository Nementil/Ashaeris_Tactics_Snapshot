using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu (menuName ="Scriptable_Objects/CharacterInfo")]
public class SO_Character : ScriptableObject
{
  //[Header("Prefabs")]
  
  [HorizontalGroup("Split",width:53)]
  [PreviewField,HideLabel,Title("Prefab", bold:false, horizontalLine:false),Space(-9)]
  public GameObject characterPrefab;

  [VerticalGroup("Split/Right")]
  [LabelText("Name"),LabelWidth(80)]
  public string characterName;
  
  [Space(4)]

  [Header("Logic")]
  public int team;
  [Space(4)]

  [Header("Locations")]
  public Vector3Int tilePosition;//Coordonnées de grid
  
  public Sprite vignette;
  [Space(4)]

  [Header("Stats")]
  public int characterLevel;
  public int characterXP;
  public int characterMovementPoint;

  public int characterActionPoint;
  public int characterHpMax;

  //public float characterDodge;
  //public int CharacterDamage;
  //public int dodge;
  
  public List<SO_Actions> characterActionList;
  public SO_Actions characterCurrentAction;
  public SO_CharacterClass characterClass;
  
  public override string ToString()
  {
      return ($"Character name: {characterPrefab.name} Team{team}  Tile:{MapManager.Instance.map[tilePosition].name} at {MapManager.Instance.map[tilePosition].gridLocation}  MoveP:{characterMovementPoint};ActionP{characterActionPoint}  ");
  }

}
