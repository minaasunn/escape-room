using UnityEngine;

public class KeypadKey : MonoBehaviour, IKeypadManager
{
    public int number;
    public KeypadManagerBase manager;

    public void OnKeyPressed()
    {
        if (manager != null)
            manager.ReceiveInput(number, gameObject.name);
    }
}