using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

[System.Serializable]
public class Character : MonoBehaviour
{

   public Highlight currentTile;
   public GameObject characterContainer;
   public GameObject damagePrefab;

   [SerializeField] public SO_Character so_character ;
   [SerializeField] public List<ActionBehavior> actionBehaviorList;
   
   [SerializeField] private ActionBehavior actionBehavior;
   [SerializeField] public CharacterStat character_instance;

   public void PointsReset()
   {
      character_instance.mouvementpointcurrent = character_instance.mouvementpointmax;
      character_instance.actionpointcurrent = character_instance.actionpointmax;
   }

   public void Update() 
   {
      if(character_instance.hpcurrent<=0)
      {
         Debug.Log(character_instance.charactername+" is dead!");
         Destroy(this.gameObject);
      }
      if(character_instance.hpcurrent>character_instance.hpmax)
      {
         character_instance.hpcurrent=character_instance.hpmax;
      }
   }

   private void OnDestroy() 
   {
      GameManager.Instance.instantiatedCurrently.Remove(this.gameObject);

      if(GameManager.Instance.instantiatedIndex>=GameManager.Instance.instantiatedCurrently.Count) 
      {
               GameManager.Instance.instantiatedIndex=0;
      }
      // else
      // {
      //          GameManager.Instance.instantiatedIndex+=1;
      // }
      
      this.currentTile.isBlocked=false;
      Debug.Log($"{this.character_instance.charactername} is removed!");   
   }
   public void EffectOnCharacter(ActionBehavior actionBehavior)
   {
      if(actionBehavior.damage>0)
      {
         var damageDealt = Damage.DamageActionBehaviorCalculator(actionBehavior,this.character_instance);
         this.character_instance.hpcurrent -= damageDealt;
         InstantiateFloatingDamage(damageDealt);
      }
      if(actionBehavior.armorDamageMagic>0 || actionBehavior.armorDamagePhysic>0)
      {
         actionBehavior.EffectOverTimeArmor(this.character_instance);
      }

      if(actionBehavior.mouvementpoint>0)
      {
         this.character_instance.mouvementpointcurrent -= actionBehavior.mouvementpoint;
      }
      if(actionBehavior.damageModifier>0)
      {
         this.character_instance.damage -= actionBehavior.damageModifier;
      }
      //Add other effect even if are 0
   }
   public void InstantiateFloatingDamage(int damage)
   {
      var FloatingDamage=Instantiate(damagePrefab,this.transform.position,Quaternion.identity,this.transform);
      if(damage>0)
      {
         FloatingDamage.GetComponent<TMP_Text>().text=damage.ToString();
      }
      else if(damage ==0)
      {
         FloatingDamage.GetComponent<TMP_Text>().color=Color.white;
         FloatingDamage.GetComponent<TMP_Text>().text="MISS";
      }
      else if (damage<0)
      {
         FloatingDamage.GetComponent<TMP_Text>().color=Color.green;
         FloatingDamage.GetComponent<TMP_Text>().text=(damage*-1).ToString();
      }
   }
}
