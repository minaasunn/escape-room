using UnityEngine;

public class ClickableButton : MonoBehaviour, IClickable
{
    public AudioClip clickSound;
    public SequenceManager sequenceManager;
    public GameObject objectToActivate;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void OnClick()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.Play();
        }

        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
        }
        
        // If this object has a NumberBlock, report it to the sequence manager
        NumberBlock numberBlock = GetComponent<NumberBlock>();
        if (numberBlock != null && sequenceManager != null)
        {
            sequenceManager.AddInput(numberBlock.number);
        }
    }
}