using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    [SerializeField] public Vector3 offset;
    // Start is called before the first frame update
    void Start()
    {
        transform.rotation=Quaternion.AngleAxis(45f,Vector3.right);
    }

    // Update is called once per frame
    void Update()
    {
        if(player==null)player=GameObject.FindWithTag("Player");
        transform.position= player.transform.position+offset;
    }
}
