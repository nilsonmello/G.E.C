using UnityEngine;
using System.Collections;

public class PauseBackgroundController : MonoBehaviour
{
    public static PauseBackgroundController Instance;

    [Header("Background Image")]
    public RectTransform backgroundImage;
    public Vector2 startPosition = new Vector2(0, 1080);
    public Vector2 targetPosition = new Vector2(0, 0);
    public float slideDuration = 0.5f;

    private Coroutine slideCoroutine;
    private bool isVisible = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        if (backgroundImage != null)
            backgroundImage.anchoredPosition = startPosition;
    }

    public void ShowBackground()
    {
        if (isVisible || backgroundImage == null) return;

        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideTo(targetPosition));
        isVisible = true;
    }

    public void HideBackground()
    {
        if (!isVisible || backgroundImage == null) return;

        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideTo(startPosition));
        isVisible = false;
    }

    private IEnumerator SlideTo(Vector2 targetPos)
    {
        Vector2 startPos = backgroundImage.anchoredPosition;
        float elapsedTime = 0f;

        while (elapsedTime < slideDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float t = elapsedTime / slideDuration;
            t = t * t * (3f - 2f * t);
            backgroundImage.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        backgroundImage.anchoredPosition = targetPos;
    }

    public IEnumerator SlideOutAndWait()
    {
        if (!isVisible || backgroundImage == null)
            yield break;

        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        slideCoroutine = StartCoroutine(SlideTo(startPosition));
        yield return new WaitForSecondsRealtime(slideDuration);
        isVisible = false;
    }
}
