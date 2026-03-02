using System.Collections;
using UnityEngine;
using UnityEngine.XR;

public class XRClick : MonoBehaviour
{
    private float raycastDist = 10f;

    public LayerMask clickableLayer;
    public Material glowMat;

    private Transform hoverObject = null;

    public XRNode handRole = XRNode.LeftHand;
    private bool gripState = false;

    void Update()
    {
        InputDevices.GetDeviceAtXRNode(handRole).TryGetFeatureValue(CommonUsages.gripButton, out bool grip);

        if (grip && !gripState) // on grip down
        {
            TryClickObject();
        }

        gripState = grip;
    }

    void TryClickObject()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, raycastDist, clickableLayer))
        {
            // Trigger the click on the hit object
            IClickable clickable = hit.transform.GetComponent<IClickable>();
            if (clickable != null)
            {
                clickable.OnClick();
            }
        }
    }

    private void FixedUpdate()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, raycastDist, clickableLayer))
        {
            if (hoverObject != hit.transform)
            {
                // Restore previous hovered object's material
                if (hoverObject != null)
                {
                    MaterialMemory mem = hoverObject.GetComponent<MaterialMemory>();
                    if (mem != null)
                        hoverObject.GetComponent<Renderer>().material = mem.originalMaterial;
                }

                // Apply glow to new hovered object
                hoverObject = hit.transform;
                hoverObject.GetComponent<Renderer>().material = glowMat;
            }
        }
        else
        {
            if (hoverObject != null)
            {
                MaterialMemory mem = hoverObject.GetComponent<MaterialMemory>();
                if (mem != null)
                    hoverObject.GetComponent<Renderer>().material = mem.originalMaterial;
                hoverObject = null;
            }
        }
    }
}