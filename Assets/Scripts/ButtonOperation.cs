using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class ButtonOperation : MonoBehaviour
{
    private SteamVR_Action_Boolean menu = SteamVR_Input.GetBooleanAction("Menu");
    private SteamVR_Action_Boolean spotLight = SteamVR_Input.GetBooleanAction("SpotLight");
    private bool lightOpen = true;
    private bool menuOpen = true;
    private float lightIntensity = 0;
    public Light headLight = null;
    public GameObject[] menuList = null;
    // Start is called before the first frame update
    void Start()
    {
        lightIntensity = headLight.intensity;
    }

    // Update is called once per frame
    void Update()
    {
        if(menu.GetStateDown(SteamVR_Input_Sources.LeftHand))
        {
            menuOpen = !menuOpen;
            foreach(GameObject item in menuList)
            {
                item.SetActive(menuOpen);
            }
        }
        if (spotLight.GetStateDown(SteamVR_Input_Sources.LeftHand))
        {
            lightOpen = !lightOpen;
            if(lightOpen)
            {
                headLight.intensity = lightIntensity;
            }
            else
            {
                headLight.intensity = 0;
            }
        }
    }
}
