using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable_Objects/CharacterClass")]
public class SO_CharacterClass: ScriptableObject 
{
    public string className {get;private set;}
    public int damage;    
    public List<SO_Actions> list;
    public float armorPhysic;//[0;1]
    public float armorMagic;//[0;1]
    public int dodge;// %

    public int mouvementpoint;
    //act bonus?
}