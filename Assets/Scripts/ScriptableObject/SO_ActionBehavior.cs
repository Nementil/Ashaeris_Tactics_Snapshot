using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "New ActionBehavior", menuName = "Scriptable_Objects/ActionBehavior")]
public class SO_ActionBehavior : ScriptableObject
{
    [Header("Prefab")]
    public string actionBehaviorName;
    [PreviewField,HideLabel,Title("Icon",bold:false,horizontalLine:false),Space(-9)]
    public Sprite actionBehaviorSprite;
    public GameObject actionBehaviorVFX;

    [Header("Stats")]
    public int actionBehaviorDuration;//total duration of effect
    public int actionBehaviorTimeLeft;//turns left until end of effect
    public int actionBehaviorStack;
    
    public int actionBehaviorDamage;
    public int actionBehaviorArmorMagic;
    public int actionBehaviorArmorPhysic;
    public int actionBehaviorDamageModifier;
    public int actionBehaviorMouvementPoint;
    public SO_Actions.damageTypes damageType;

    public bool actionBehaviorIsStackable;//cumul intensity
    public bool actionBehaviorIsRefreshable;//duration refresh
    public bool actionBehaviorOnGround;
}
