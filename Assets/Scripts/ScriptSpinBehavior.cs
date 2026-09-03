using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptSpinBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0f, 1000.0f*Time.deltaTime, 0f));
    }
}
