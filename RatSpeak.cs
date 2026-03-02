using UnityEngine;

public class RatSpeak : MonoBehaviour
{
    public GameObject chatBubble;

    public void OnClick()
    {
        if (chatBubble != null)
            chatBubble.SetActive(true);
    }
}
