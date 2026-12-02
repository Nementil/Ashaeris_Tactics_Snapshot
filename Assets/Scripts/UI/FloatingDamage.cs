using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingDamage : MonoBehaviour
{
    void Start()
    {
        transform.rotation=Quaternion.LookRotation(transform.position-Camera.main.transform.position);
        Destroy(gameObject,1f);
    }
}
