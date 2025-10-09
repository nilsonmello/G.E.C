using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;

    [Header("Transition Settings")]
    public Image fadeImage;
    public float fadeDuration = 1f;
    
    private bool isTransitioning = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupFadeImage();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void SetupFadeImage()
    {
        if (fadeImage == null)
        {
            CreateFadeCanvas();
        }
        
        fadeImage.gameObject.SetActive(true);
        fadeImage.raycastTarget = false;
        fadeImage.color = new Color(0, 0, 0, 0);
    }

    void CreateFadeCanvas()
    {
        GameObject canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(transform);
        
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        GraphicRaycaster raycaster = canvasObj.AddComponent<GraphicRaycaster>();

        GameObject imageObj = new GameObject("FadeImage");
        imageObj.transform.SetParent(canvasObj.transform);
        
        fadeImage = imageObj.AddComponent<Image>();
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.raycastTarget = false;
        
        RectTransform rect = fadeImage.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public void TransitionToScene(string sceneName)
    {
        if (!isTransitioning)
        {
            StartCoroutine(TransitionCoroutine(sceneName));
        }
    }

    private IEnumerator TransitionCoroutine(string sceneName)
    {
        isTransitioning = true;

        Debug.Log("Starting scene transition to: " + sceneName);

        yield return StartCoroutine(Fade(0f, 1f));
        
        Debug.Log("Fade In complete, loading scene");

        SceneManager.LoadScene(sceneName);
        
        yield return null;
        
        Debug.Log("Scene loaded, starting Fade Out");

        yield return StartCoroutine(Fade(1f, 0f));

        Debug.Log("Scene transition complete");

        isTransitioning = false;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeImage == null) yield break;

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            float alpha = Mathf.Lerp(from, to, elapsedTime / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, to);
    }

    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}