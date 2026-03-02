using UnityEngine;

public abstract class KeypadManagerBase : MonoBehaviour
{
    public abstract void ReceiveInput(int number, string keyName);
}