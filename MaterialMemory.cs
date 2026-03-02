using UnityEngine;

public class MaterialMemory : MonoBehaviour
{
    public Material originalMaterial { get; private set; }

    void Start()
    {
        originalMaterial = GetComponent<Renderer>().material;
    }
}