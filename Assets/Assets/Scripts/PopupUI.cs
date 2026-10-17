using System.Collections;
using UnityEngine;
using TMPro;

public class PopupUI : MonoBehaviour
{
    [Header("References")]
    public TMP_Text popupText;
    public CanvasGroup canvasGroup;

    [Header("Animasi")]
    public float fadeInTime = 0.15f;
    public float fadeOutTime = 0.4f;
    public float startScale = 0.7f;

    private Coroutine current;

    void Awake()
    {
        if (canvasGroup != null) canvasGroup.alpha = 0f;
    }

    public void Show(string message, Color color, float duration = 1.2f, float size = 1f)
    {
        if (current != null) StopCoroutine(current);
        current = StartCoroutine(PopupRoutine(message, color, duration, size));
    }

    IEnumerator PopupRoutine(string message, Color color, float duration, float size)
    {
        popupText.text = message;
        popupText.color = color;

        Transform t = popupText.transform;
        Vector3 targetScale = Vector3.one * size;

        // Muncul (fade in + membesar)
        float time = 0f;
        while (time < fadeInTime)
        {
            time += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(time / fadeInTime);
            canvasGroup.alpha = p;
            t.localScale = Vector3.Lerp(targetScale * startScale, targetScale, p);
            yield return null;
        }
        canvasGroup.alpha = 1f;
        t.localScale = targetScale;

        // Tahan
        yield return new WaitForSecondsRealtime(duration);

        // Hilang (fade out)
        time = 0f;
        while (time < fadeOutTime)
        {
            time += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(time / fadeOutTime);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        current = null;
    }
}