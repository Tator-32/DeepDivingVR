using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class LRBoxOpen : MonoBehaviour
{
    public GameObject leftFront = null;
    public GameObject rightFront = null;
    public LinearMapping getValue = null;
    public float value = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        value = getValue.value;
        if(getValue.value < 0.5)
        {
            leftFront.transform.localPosition = new Vector3(0.2f, 0f, -0.4f * (1 - 2.0f * value));
        }
        if (getValue.value >= 0.5)
        {
            rightFront.transform.localPosition = new Vector3(0.2f, 0f, 0.4f * 2.0f * (value - 0.5f));
        }

    }
}
