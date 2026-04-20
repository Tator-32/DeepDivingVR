using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class PlayerMotion : MonoBehaviour
{
    public bool scriptOpen = false;
    public SteamVR_Action_Vector2 leftHandInput = null;
    public SteamVR_Action_Vector2 rightHandInputVertical = null;
    public SteamVR_Action_Boolean rightHandInputHorizontalWest = null;
    public SteamVR_Action_Boolean rightHandInputHorizontalEast = null;
    public float moveSpeed = 1;
    public float rotateSpeed = 1;
    private SteamVR_Action_Boolean speedUp = SteamVR_Input.GetBooleanAction("SpeedUp");

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(scriptOpen)
        {
            if (speedUp.GetStateDown(SteamVR_Input_Sources.LeftHand))
            {
                moveSpeed = 3;
            } 
            else if(speedUp.GetStateUp(SteamVR_Input_Sources.LeftHand))
            {
                moveSpeed = 1;
            }

            var localMovement = new Vector3(leftHandInput.axis.x, 0, leftHandInput.axis.y);
            var worldMovement = Player.instance.hmdTransform.TransformDirection(localMovement);
            var worldMovementOfPlane = Vector3.ProjectOnPlane(worldMovement, Vector3.up);
            transform.position += moveSpeed * Time.deltaTime * worldMovementOfPlane;
            transform.position += moveSpeed * Time.deltaTime * Vector3.up * rightHandInputVertical.axis.y;
        }
    }
}
