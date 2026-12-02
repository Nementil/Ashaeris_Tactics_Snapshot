using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class CharacterStat
{
    public bool isInstantiated;
    public Vector3Int tilePosition;
    public string charactername;
    public int level;
    public int xp;
    public int hpcurrent;
    public int hpmax;
    public int mouvementpointcurrent;
    public int mouvementpointmax;
    public int actionpointcurrent;
    public int actionpointmax;
    public SO_Actions action;
    public List<SO_Actions> actionlist;
    public SO_Character so_character;
    private object actionBehaviorList;
    public int damage;
    public float armorMagic;
    public float armorPhysic;
    public int dodge;

    public int team ;

    public CharacterStat(SO_Character character)
   {
        charactername = character.name;
        so_character = character;
        tilePosition = character.tilePosition;
        level = character.characterLevel;
        xp = character.characterXP;
        team=character.team;

        armorPhysic = character.characterClass.armorPhysic;
        armorMagic = character.characterClass.armorMagic;
        dodge = character.characterClass.dodge;
        damage = character.characterClass.damage;//ClassCharacter

        hpmax = character.characterHpMax;
        hpcurrent = character.characterHpMax;
        
        mouvementpointmax = character.characterClass.mouvementpoint;
        mouvementpointcurrent = mouvementpointmax;
        
        actionpointmax = character.characterActionPoint;
        actionpointcurrent = character.characterActionPoint;
        
        action = character.characterActionList[0];
        actionlist = character.characterClass.list;
        actionBehaviorList = new();
   }
   override public string ToString()
   {
     string result=""; 
     if(this.team==1) result+=$"<color=red>{this.charactername}</color>";
     if(this.team!=1) result+=$"<color=blue>{this.charactername}</color>";
     result += $"[{this.hpcurrent}/{this.hpmax}] Class:{this.so_character.characterClass.name} Team:{this.team} \nAction Point: {this.actionpointcurrent} | Mouvement Point: {this.mouvementpointcurrent} \nPhysical Armor:{this.armorPhysic*100}% | Magical Armor:{this.armorMagic*100}% | Dodge:{this.dodge}% \n";
     return result;
   }
}
