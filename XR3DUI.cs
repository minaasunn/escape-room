using UnityEngine;
using UnityEngine.XR;
using UnityEngine.UI;

public class XR3dUI : MonoBehaviour
{
    public LayerMask castLayer;
    public Transform handTrans;
    public AudioClip clickSound;
    public float volume = 0.2f;

    private float raycastDist = 50;
    Transform hitTrans;

    public XRNode handRole = XRNode.LeftHand;
    bool gripState = false;

    void Update()
    {
        InputDevices.GetDeviceAtXRNode(handRole).TryGetFeatureValue(CommonUsages.gripButton, out bool grip);

        if (grip && !gripState)
        {
            if (Physics.Raycast(handTrans.position, handTrans.forward, out RaycastHit hit, raycastDist, castLayer))
            {
                hitTrans = hit.transform;
                AudioSource.PlayClipAtPoint(clickSound, handTrans.position, volume);

                // Pass the clicked object to whatever keypad manager is listening
                IKeypadManager keypad = hitTrans.GetComponent<IKeypadManager>();
                if (keypad != null)
                {
                    keypad.OnKeyPressed();
                }
            }
        }
        gripState = grip;
    }

    void FixedUpdate()
    {
        if (Physics.Raycast(handTrans.position, handTrans.forward, out RaycastHit hit, raycastDist, castLayer))
        {
            if (hitTrans != null && hit.transform != hitTrans)
            {
                hitTrans.GetComponent<Image>().color = Color.white;
            }
            hitTrans = hit.transform;
            hitTrans.GetComponent<Image>().color = new Color(0.7f, 0.7f, 0.7f);
        }
        else if (hitTrans != null)
        {
            hitTrans.GetComponent<Image>().color = Color.white;
            hitTrans = null;
        }
    }
}