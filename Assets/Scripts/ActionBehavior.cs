using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ActionBehavior
{
    private int currentTurn;
    public SO_ActionBehavior so_actionbehavior;
    //Duration of Effect
    public int duration;
    public int timeLeft;
    //public int turnAtStart;

    //Stats of Effect
    public int damage;
    public int mouvementpoint;
    public float armorDamageMagic;
    public float armorDamagePhysic;
    public int damageModifier;
    public SO_Actions.damageTypes damageType;
    
    //Info on Effect
    public string actionBehaviorName;
    public Sprite sprite;//icon de effet
    public GameObject behaviorVFX;
    
    private SO_Actions action;

    // private void OnTurnChanged(int turn)
    // {
    //     currentTurn = turn;
    // }

    // private void Start() 
    // {
    //     GameManager.OnTurnChanged += OnTurnChanged;
    // }
    // private void OnDestroy() 
    // {
    //     GameManager.OnTurnChanged -= OnTurnChanged;
    // }
    public ActionBehavior(SO_ActionBehavior so_actionBehavior)
    {
        so_actionbehavior = so_actionBehavior;
        actionBehaviorName = so_actionBehavior.name;
        duration = so_actionbehavior.actionBehaviorDuration;//durée totale de l'effet
        timeLeft = so_actionbehavior.actionBehaviorDuration;//durée actuellle de l'effet comparé a turn?

        damage = so_actionbehavior.actionBehaviorDamage;
        damageType= so_actionBehavior.damageType;

        //Modifier to Target Stat
        mouvementpoint =so_actionBehavior.actionBehaviorMouvementPoint;
        armorDamageMagic = so_actionBehavior.actionBehaviorArmorMagic;
        armorDamagePhysic = so_actionBehavior.actionBehaviorArmorPhysic;
        damageModifier = so_actionBehavior.actionBehaviorDamageModifier;

        behaviorVFX = so_actionbehavior.actionBehaviorVFX;
        //turnAtStart = GameManager.Instance.currentTurn;

        GameManager.OnTurnChanged += OnTurnChanged;
    }

    private void OnTurnChanged(int turn)
    {
        timeLeft--;
    }

    public int EffectOverTime(ActionBehavior actionBehavior)
    {
        return actionBehavior.damage;
    }

    public void EffectOverTimeArmor (CharacterStat characterStat)
    {
        characterStat.armorMagic -= this.armorDamageMagic;
        characterStat.armorPhysic -= this.armorDamagePhysic;
    }

    public void EffectCleanUp(CharacterStat characterStats)//mvt, armorM, armorP,dmgRed  
    {
        characterStats.armorMagic += this.armorDamageMagic;
        characterStats.armorPhysic += this.armorDamageMagic;
        characterStats.mouvementpointmax += this.mouvementpoint;
        characterStats.damage += this.damage;
    } 
}
