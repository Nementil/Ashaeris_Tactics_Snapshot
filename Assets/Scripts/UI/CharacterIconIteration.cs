using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class CharacterIconIteration : MonoBehaviour
{
    [SerializeField] public GameObject gmVignette;
    private int gmCount;

    public List<GameObject> instantiatedChild;
    public GameObject hpCurrentPrefab;
    
    private void Start() 
    {
        instantiatedChild=new List<GameObject>();
        GameManager.OnInstantiatedChanged += OnInstantiatedChange;
    }

    private void OnDisable() 
    {
        GameManager.OnInstantiatedChanged -= OnInstantiatedChange;
    }

    private void Update() {
        if( gmCount > 0)
        {
            // Debug.Log($"CharacterIcon {GameManager.Instance.instantiatedCurrently.Count} VS {instantiatedChild.Count}");
            //--------
            if(GameManager.Instance.instantiatedCurrently.Count != instantiatedChild.Count)
            {
                instantiatedChild=HPPrefabInstantiate(instantiatedChild);
                return;
            }
            //---------
            for (var i = 0; i < instantiatedChild.Count; i++)
            {
                var instantiatedCurrently = GameManager.Instance.instantiatedCurrently[i].GetComponent<Character>().character_instance;
                instantiatedChild[i].GetComponent<TMP_Text>().text = $"{instantiatedCurrently.hpcurrent}/{instantiatedCurrently.hpmax}";
            }
        }
    }

    private void OnInstantiatedChange(int instantiated)
    {
        if(GameManager.Instance.instantiatedCurrently.Count>0)
        {
            gmCount = transform.childCount;
            for (int i = 0; i < gmCount; i++)
            {
                if(i>GameManager.Instance.instantiatedCurrently.Count-1)
                {
                    transform.GetChild(i).gameObject.SetActive(false);
                }

                else if(i<=GameManager.Instance.instantiatedCurrently.Count)
                {
                    transform.GetChild(i).gameObject.SetActive(true);

                    gmVignette = transform.GetChild(i).GetChild(0).GetChild(0).GetChild(0).gameObject;

                    if(GameManager.Instance.instantiatedCurrently[i].GetComponent<Character>().so_character.vignette!=null)
                    {
                        gmVignette.GetComponent<Image>().sprite = GameManager.Instance.instantiatedCurrently[i].GetComponent<Character>().so_character.vignette;
                    }
                    if(gmVignette.transform.childCount==0)
                    {
                        instantiatedChild.Add(Instantiate(hpCurrentPrefab, transform.GetChild(i).GetChild(0)));
                        instantiatedChild.Last().GetComponent<RectTransform>().transform.position += new Vector3(0,-70,0);
                        instantiatedChild.Last().transform.SetParent(gmVignette.transform);
                    }
                }
            }
        }
    }
    private List<GameObject> HPPrefabInstantiate(List<GameObject> listPrefab)
    {
        if(listPrefab.Count!=0)
        {
            foreach (var item in listPrefab)
            {
                Destroy(item);
            }
            listPrefab=new List<GameObject>();
        }
        
        Debug.Log("gmCount= "+GameManager.Instance.instantiatedCurrently.Count);
        GameObject gmVignetteInstance=null;
        for (int i = 0; i < GameManager.Instance.instantiatedCurrently.Count; i++)
        {
            listPrefab.Add(Instantiate(hpCurrentPrefab, transform.GetChild(i).GetChild(0)));
            gmVignetteInstance = transform.GetChild(i).GetChild(0).GetChild(0).GetChild(0).gameObject;
            listPrefab.Last().GetComponent<RectTransform>().transform.position += new Vector3(0,-70,0);
            listPrefab.Last().transform.SetParent(gmVignetteInstance.transform);
        }
        //Debug.Log($"<color=blue>CharacterIcon {GameManager.Instance.instantiatedCurrently.Count} VS {instantiatedChild.Count} VS {listPrefab.Count}</color>");
        return listPrefab;
    }
}
