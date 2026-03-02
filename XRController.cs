using UnityEngine;
using UnityEngine.XR;
// using TMPro;

public class XRController : MonoBehaviour
{
    // public TextMeshPro outText;
    public XRNode handRole = XRNode.LeftHand;
    Animator anim;

    void Start()
    {
        // Get the component's animator on start to be able to use the animations
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        InputDevice controller = InputDevices.GetDeviceAtXRNode(handRole);
        // outText.text = "none";

        controller.TryGetFeatureValue(CommonUsages.triggerButton, out bool trigger);
        anim.SetBool("Trigger", trigger);

        if (trigger)
        {
            Debug.Log("trigger");
            // outText.text = "trigger";
        }

        controller.TryGetFeatureValue(CommonUsages.gripButton, out bool grip);
        anim.SetBool("Grip", grip);

        if (grip)
        {
            Debug.Log("grip");
            // outText.text = "grip";
        }

        // controller.TryGetFeatureValue(CommonUsages.primaryButton, out bool primaryBtn);
        // if (primaryBtn)
        // {
        //     Debug.Log("primary button");
        //     // outText.text = "primary Button";
        // }

        // controller.TryGetFeatureValue(CommonUsages.secondaryButton, out bool secondaryBtn);
        // if (secondaryBtn)
        // {
        //     Debug.Log("secondary button");
        //     // outText.text = "secondary Button";
        // }

        // controller.TryGetFeatureValue(CommonUsages.menuButton, out bool menuBtn);
        // if (menuBtn)
        // {
        //     Debug.Log("menu button");
        //     // outText.text = "menu Button";
        // }
    }
}