using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Damage
{
    public static int DamageActionCalculator(CharacterStat attackerStat,SO_Actions so_action,CharacterStat defenderStat)
    {
        int damageDealt = 0;
        if(so_action.actionDamage<0) //Case Heal
        {
            return so_action.actionDamage;
        }

        if(Random.Range(0,100)>attackerStat.dodge)
        {
            if(so_action.damageType==SO_Actions.damageTypes.magical ||so_action.damageType== 0)
            {
                damageDealt = (int)Mathf.Ceil((so_action.actionDamage+attackerStat.damage)-((so_action.actionDamage+attackerStat.damage)*defenderStat.armorMagic));
            }
            else if(so_action.damageType==SO_Actions.damageTypes.physical)
            {
                damageDealt = (int)Mathf.Ceil((so_action.actionDamage+attackerStat.damage)-((so_action.actionDamage+attackerStat.damage)*defenderStat.armorPhysic));
            }            
        }
        return damageDealt;
    }

    public static int DamageActionBehaviorCalculator(ActionBehavior actionBehavior,CharacterStat defenderStat)
    {
        int damageDealt;
        if(actionBehavior.damageType==SO_Actions.damageTypes.magical)
        {
            damageDealt = (int)Mathf.Ceil(actionBehavior.damage-(actionBehavior.damage*defenderStat.armorMagic));
        }

        else if(actionBehavior.damageType==SO_Actions.damageTypes.physical)
        {
           damageDealt = (int)Mathf.Ceil(actionBehavior.damage-(actionBehavior.damage*defenderStat.armorPhysic));
        }

        else //(actionBehavior.damageType==SO_ActionBehavior.damageTypes.neutral)
        {
            damageDealt=actionBehavior.damage;
        }

        return damageDealt;
    }

    // public int DamageTileCalculator()
    // {

    //     return 0;
    // }
}
