using UnityEngine;
using UnityEngine.XR;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    int rayCastDistance = 20;
    public LayerMask UILayer;
    Transform pointer;
    Transform target;

    void Start()
    {
        pointer = GameObject.FindGameObjectWithTag("Pointer").transform;
    }

    void Update()
    {
        InputDevice controller = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        controller.TryGetFeatureValue(CommonUsages.triggerButton, out bool trigger);
        if (trigger)
        {
            if (Physics.Raycast(pointer.position, pointer.forward, out RaycastHit hit, rayCastDistance, UILayer))
            {
                target = hit.transform;
                target.SendMessage("ClickAction");

                if (target.name == "Button1")
                {
                    SceneManager.LoadScene("Module 1");
                }
                else if (target.name == "Button2")
                {
                    //do something
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (Physics.Raycast(pointer.position, pointer.forward, out RaycastHit hit, rayCastDistance, UILayer))
        {
            target = hit.transform;
            target.SendMessage("HoverAction", true);
        }
        else if (target != null)
        {
            target.SendMessage("HoverAction", false);
            target = null; ;
        }
    }
}
