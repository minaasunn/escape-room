using System.Collections.Generic;
using UnityEngine;

public class SequenceManager : MonoBehaviour
{

    public int[] correctSequence;
    public GameObject rewardPrefab;
    public Transform spawnPoint;
    public AudioClip successSound;
    public float volume = 0.5f;

    private List<int> inputSequence = new List<int>();

    public void AddInput(int number)
    {
        inputSequence.Add(number);
        Debug.Log("Input: " + string.Join(", ", inputSequence));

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
            AudioSource.PlayClipAtPoint(successSound, spawnPoint.position, volume);
            GameObject spawned = Instantiate(rewardPrefab, spawnPoint.position, spawnPoint.rotation);
            spawned.transform.localScale = spawnPoint.localScale;
            inputSequence.Clear();
        }
    }
}