using UnityEngine;

public class Coin : MonoBehaviour
{
    public AudioClip collectSound;
    public float volume = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Piggy"))
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position, volume);
            Destroy(gameObject);
        }

    }
}