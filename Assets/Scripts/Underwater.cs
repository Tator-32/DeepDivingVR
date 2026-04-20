using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Underwater : MonoBehaviour
{
    public GameObject cm;//相机

    public GameObject checkObject;//角色

    public Color fogcolor= new Color(0, 0.4f, 0.7f, 0.6f);
    public float density=0.04f;

    private float blurspread = 0.3f;
    void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = fogcolor;//颜色浅蓝
        RenderSettings.fogDensity = density;
        Debug.Log("aaaaa");
    }
    /*void Update()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = fogcolor;//颜色浅蓝
        RenderSettings.fogDensity = density;
    }*/
    /*void OnTriggerStay(Collider col)
    {
        if (col.gameObject == checkObject)
        {
            //开启Fog(雾)
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0, 0.4f, 0.7f, 0.6f);//颜色浅蓝
            RenderSettings.fogDensity = 0.04f;
        }
    }
    //离开水下时,关闭Blur和Fog
    void OnTriggerExit(Collider col)
    {
        if (col.gameObject == checkObject)
        {
         //   cm.GetComponent<Blur>().enabled = false;
           // RenderSettings.fog = false;

        }
    }*/
}
