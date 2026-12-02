using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharacterInfoUI : MonoBehaviour
{
    private void Awake() 
    {
        transform.GetChild(0).GetComponent<TMP_Text>().text="";
    }
    private void Update() {
        if(GameManager.Instance.State!=GameState.InstantiateCharacters)
        {
            transform.GetChild(0).GetComponent<TMP_Text>().text=GameManager.Instance.instantiatedCurrently[GameManager.Instance.instantiatedIndex].GetComponent<Character>().character_instance.ToString();
        }
    }
}
