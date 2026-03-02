using System.Collections;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Transform destination;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(TeleportWithFade(other.transform.parent));
        }
    }

    IEnumerator TeleportWithFade(Transform player)
    {
        yield return StartCoroutine(FadeScreen.instance.FadeToBlack());

        Vector3 cameraOffset = Camera.main.transform.position - player.position;
        cameraOffset.y = 0;

        player.position = destination.position - cameraOffset;
        player.rotation = destination.rotation;
        yield return StartCoroutine(FadeScreen.instance.FadeFromBlack());
    }
}