using UnityEngine;
using UnityEngine.UI;
using System;

public class ScreenFade : MonoBehaviour
{
    public static ScreenFade Instance { get; private set; }

    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeDuration = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        fadePanel.gameObject.SetActive(true);
        FadeIn();
    }

    public void FadeOut(Action onComplete = null)
    {
        StartCoroutine(Fade(1f, onComplete));
    }

    public void FadeIn(Action onComplete = null)
    {
        StartCoroutine(Fade(0f, onComplete));
    }

    private System.Collections.IEnumerator Fade(float targetAlpha, Action onComplete)
    {
        float elapsedTime = 0f;
        Color color = fadePanel.color;
        float startAlpha = color.a;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            color.a = alpha;
            fadePanel.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        fadePanel.color = color;
        onComplete?.Invoke();
    }
}