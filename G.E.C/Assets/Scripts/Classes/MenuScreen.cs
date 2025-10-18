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
    private MenuButtonEffects[] buttonEffects;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        buttonEffects = GetComponentsInChildren<MenuButtonEffects>(true);

        canvasGroup.alpha = 1f;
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

        if (buttonEffects != null)
        {
            foreach (var buttonEffect in buttonEffects)
            {
                if (buttonEffect != null)
                    buttonEffect.OnScreenShown();
            }
        }
        
        if (buttonEffects == null || buttonEffects.Length == 0)
        {
            canvasGroup.alpha = 1f;
        }
    }

    public virtual void OnHide()
    {
        if (!gameObject.activeInHierarchy || isTransitioning) return;

        StopAllCoroutines();

        if (buttonEffects != null)
        {
            foreach (var buttonEffect in buttonEffects)
            {
                if (buttonEffect != null)
                    buttonEffect.OnScreenHidden();
            }
        }

        if (buttonEffects == null || buttonEffects.Length == 0)
        {
            gameObject.SetActive(false);
            isTransitioning = false;
        }
        else
        {
            StartCoroutine(DeactivateAfterButtonFade());
        }
    }

    private IEnumerator DeactivateAfterButtonFade()
    {
        isTransitioning = true;
        
        float maxFadeTime = 0f;
        foreach (var buttonEffect in buttonEffects)
        {
            if (buttonEffect != null)
            {
                float buttonFadeTime = buttonEffect.disappearDelay + buttonEffect.fadeOutDuration;
                if (buttonFadeTime > maxFadeTime)
                    maxFadeTime = buttonFadeTime;
            }
        }
        
        yield return new WaitForSecondsRealtime(maxFadeTime);
        
        gameObject.SetActive(false);
        isTransitioning = false;

        OnFadeOutComplete();
    }

    public virtual void OnHideImmediate()
    {
        StopAllCoroutines();

        if (buttonEffects != null)
        {
            foreach (var buttonEffect in buttonEffects)
            {
                if (buttonEffect != null)
                    buttonEffect.OnScreenHiddenImmediate();
            }
        }

        gameObject.SetActive(false);
        isTransitioning = false;
    }

    protected virtual void OnFadeOutComplete() { }

    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}