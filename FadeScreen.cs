using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeScreen : MonoBehaviour
{
    public static FadeScreen instance;
    private Image fadeImage;
    public float fadeDuration = 0.7f;

    void Awake()
    {
        instance = this;
        fadeImage = GetComponent<Image>();
    }

    public IEnumerator FadeToBlack()
    {
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / fadeDuration;
            fadeImage.color = new Color(0, 0, 0, t);
            yield return null;
        }
    }

    public IEnumerator FadeFromBlack()
    {
        float t = 1;
        while (t > 0)
        {
            t -= Time.deltaTime / fadeDuration;
            fadeImage.color = new Color(0, 0, 0, t);
            yield return null;
        }
    }
}