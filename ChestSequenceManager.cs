using System.Collections.Generic;
using UnityEngine;

public class ChestSequenceManager : KeypadManagerBase
{
    public int[] correctSequence;
    public GameObject rewardPrefab;
    public Transform spawnPoint;
    public AudioClip successSound;
    public float successVolume = 1f;

    private List<int> inputSequence = new List<int>();

    public override void ReceiveInput(int number, string keyName)
    {
        inputSequence.Add(number);

        for (int i = 0; i < inputSequence.Count; i++)
        {
            if (inputSequence[i] != correctSequence[i])
            {
                inputSequence.Clear();
                return;
            }
        }

        if (inputSequence.Count == correctSequence.Length)
        {
            AudioSource.PlayClipAtPoint(successSound, spawnPoint.position, successVolume);
            GameObject spawned = Instantiate(rewardPrefab, spawnPoint.position, spawnPoint.rotation);
            spawned.transform.localScale = spawnPoint.localScale;
            inputSequence.Clear();
        }
    }
}