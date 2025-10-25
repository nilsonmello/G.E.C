using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;

    [Header("Transition Settings")]
    public float fadeDuration = 1f;
    
    private Image persistentFadeImage;
    private bool isTransitioning = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            CreatePersistentFadeCanvas();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void CreatePersistentFadeCanvas()
    {
        GameObject canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(transform);
        
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject imageObj = new GameObject("PersistentFadeImage");
        imageObj.transform.SetParent(canvasObj.transform);
        
        persistentFadeImage = imageObj.AddComponent<Image>();
        persistentFadeImage.color = new Color(0, 0, 0, 0);
        persistentFadeImage.raycastTarget = false;
        
        RectTransform rect = persistentFadeImage.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        
        persistentFadeImage.gameObject.SetActive(true);
    }

    public void TransitionToScene(string sceneName, Action preSceneLoadAction = null, Action postSceneLoadAction = null)
    {
        if (!isTransitioning)
        {
            StartCoroutine(TransitionCoroutine(sceneName, preSceneLoadAction, postSceneLoadAction));
        }
    }

    private IEnumerator TransitionCoroutine(string sceneName, Action preSceneLoadAction, Action postSceneLoadAction)
    {
        isTransitioning = true;

        yield return StartCoroutine(Fade(0f, 1f));

        if (PauseBackgroundController.Instance != null)
            PauseBackgroundController.Instance.HideBackground();
            
        preSceneLoadAction?.Invoke();

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        asyncLoad.allowSceneActivation = true;

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        yield return null;
        yield return null;

        postSceneLoadAction?.Invoke(); 
        
        yield return null; 

        yield return StartCoroutine(Fade(1f, 0f));

        isTransitioning = false;
    }

    public IEnumerator Fade(float from, float to)
    {
        if (persistentFadeImage == null) yield break;

        if (!persistentFadeImage.gameObject.activeInHierarchy)
            persistentFadeImage.gameObject.SetActive(true);

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            float alpha = Mathf.Lerp(from, to, elapsedTime / fadeDuration);
            persistentFadeImage.color = new Color(0, 0, 0, alpha);
            
            elapsedTime += Time.unscaledDeltaTime;
            
            yield return null;
        }

        persistentFadeImage.color = new Color(0, 0, 0, to);

        if (to == 0f)
        {
            persistentFadeImage.gameObject.SetActive(false);
        }
    }

    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}