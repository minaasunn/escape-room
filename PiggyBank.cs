using UnityEngine;

public class PiggyBank : MonoBehaviour
{
    public GameObject pwPrefab;
    public Transform spawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            GameObject spawned = Instantiate(pwPrefab, spawnPoint.position, spawnPoint.rotation);
            spawned.transform.localScale = spawnPoint.localScale;
        }
    }
}