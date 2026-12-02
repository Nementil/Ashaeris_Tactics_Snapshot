using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DropdownAction : MonoBehaviour
{
   [SerializeField] SO_Actions actions;
   [SerializeField] GameObject label;
   private GameObject characterCurrent;
   
   private void Awake() 
   {
      //label.GetComponent<TMP_Text>().text = null;
      GetComponent<TMP_Dropdown>().ClearOptions();
   }
   private void Update() 
   {
      if(GameManager.Instance.State!=GameState.InstantiateCharacters)
      {
         characterCurrent = GameManager.Instance.instantiatedCurrently[GameManager.Instance.instantiatedIndex];
         var character_instance = characterCurrent.GetComponent<Character>().character_instance;
         int ap_current = -1;

         if(GetComponent<TMP_Dropdown>().options.Count != character_instance.actionlist.Count)
         {
            GetComponent<TMP_Dropdown>().ClearOptions();
            List<string> options = new(new string [character_instance.actionlist.Count]);
            GetComponent<TMP_Dropdown>().AddOptions(options);
            if(label.GetComponent<TMP_Text>().text==null || label.GetComponent<TMP_Text>().text=="")
            {
               label.GetComponent<TMP_Text>().text = $"{character_instance.actionlist[0].actionName} {character_instance.actionlist[0].actionPointCost} => {character_instance.actionpointcurrent}/{character_instance.actionpointmax}";
               ap_current=character_instance.actionpointcurrent;
            }
         }

         else if (ap_current != character_instance.actionpointcurrent)
         {
            label.GetComponent<TMP_Text>().text = $"{character_instance.actionlist[GetComponent<TMP_Dropdown>().value].actionName} {character_instance.actionlist[GetComponent<TMP_Dropdown>().value].actionPointCost}";
            if(character_instance.actionlist[GetComponent<TMP_Dropdown>().value].actionDamage>0)
            {
               label.GetComponent<TMP_Text>().text+=$"=> <color=red>{character_instance.actionlist[GetComponent<TMP_Dropdown>().value].actionDamage}+{character_instance.damage}</color> {character_instance.actionlist[GetComponent<TMP_Dropdown>().value].damageType}";
            }
            else 
            {
               label.GetComponent<TMP_Text>().text+=$"=> <color=green>{character_instance.actionlist[GetComponent<TMP_Dropdown>().value].actionDamage*-1}</color> {character_instance.actionlist[GetComponent<TMP_Dropdown>().value].damageType}";
            }
            Debug.Log("Else from dropdownAction");
         }

         for(int i=0; i<character_instance.actionlist.Count;i++)
         {
            GetComponent<TMP_Dropdown>().options[i].text = $"{character_instance.actionlist[i].actionName } {character_instance.actionlist[i].actionPointCost} AP";
            if(character_instance.actionlist[i].actionDamage>0)
            {
              GetComponent<TMP_Dropdown>().options[i].text+=$"=> <color=red>{character_instance.actionlist[i].actionDamage}+{character_instance.damage}</color> {character_instance.actionlist[i].damageType}";
            }
            
            else if(character_instance.actionlist[i].actionDamage<0)
            {
               GetComponent<TMP_Dropdown>().options[i].text+=$"=> <color=green>{character_instance.actionlist[i].actionDamage*-1}</color> {character_instance.actionlist[i].damageType}";
            }
         }

         characterCurrent.GetComponent<Character>().character_instance.action=character_instance.actionlist[GetComponent<TMP_Dropdown>().value];
      }
   } 
}
