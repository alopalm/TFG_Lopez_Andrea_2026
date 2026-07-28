using UnityEngine;
using System.Collections;

public class FadeInPanel : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float duracion = 0.4f;

    void OnEnable()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float t = 0;
        canvasGroup.alpha = 0;
        while (t < duracion)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(t / duracion);
            yield return null;
        }
        canvasGroup.alpha = 1;
    }
}