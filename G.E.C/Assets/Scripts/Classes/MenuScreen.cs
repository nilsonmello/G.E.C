using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MenuScreen : MonoBehaviour
{
    [Header("Screen Settings")]
    public string screenId;

    [Header("Fade Settings")]
    public float fadeDuration = 0.3f;
    public CanvasGroup canvasGroup;

    private bool isTransitioning = false;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
    
    public void OnResumeButtonPressed()
    {
        MenuManager.Instance.CloseTabScreen();
    }

    public virtual void OnShow()
    {
        if (!gameObject.activeInHierarchy)
            gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(FadeIn());
    }

    public virtual void OnHide()
    {
        if (!gameObject.activeInHierarchy || isTransitioning) return;

        StopAllCoroutines();
        StartCoroutine(FadeOutAndDeactivate());
    }

    public virtual void OnHideImmediate()
    {
        StopAllCoroutines();

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        gameObject.SetActive(false);
        isTransitioning = false;
    }

    private IEnumerator FadeIn()
    {
        isTransitioning = true;
        canvasGroup.alpha = 0f;

        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            elapsedTime += Time.unscaledDeltaTime; 
            yield return null;
        }

        canvasGroup.alpha = 1f;
        isTransitioning = false;
    }

    private IEnumerator FadeOutAndDeactivate()
    {
        isTransitioning = true;
        canvasGroup.alpha = 1f;

        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            elapsedTime += Time.unscaledDeltaTime; 
            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
        isTransitioning = false;

        OnFadeOutComplete();
    }

    protected virtual void OnFadeOutComplete() { }

    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}