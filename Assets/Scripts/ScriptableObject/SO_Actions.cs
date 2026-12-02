using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

[CreateAssetMenu(fileName = "New Action", menuName = "Scriptable_Objects/Action")]
public class SO_Actions : SerializedScriptableObject
{
    [Header("Prefabs")]
    public string actionName;
    [HorizontalGroup("Split",width:53)]
    [PreviewField,HideLabel,Title("Icon", bold:false, horizontalLine:false),Space(-9)]
    public Sprite sprite;
    [VerticalGroup("Split/Right")]
    [LabelText("Prefab FX"),LabelWidth(80)]
    public GameObject actionPrefab;

    public SO_ActionBehavior so_actionBehavior;
    
    [Header("Stats")]
    public damageTypes damageType;
    public int actionPointCost;
    public int actionDamage;
    public int actionRange;
    public int actionCD;
    
    public string[] actionShape;
    public bool isSelfTargetable;
    public enum damageTypes
    {
        physical,
        magical,
        neutral
    }
}
