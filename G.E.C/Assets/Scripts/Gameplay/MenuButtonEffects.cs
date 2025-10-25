using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class MenuButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    [Header("Fade Settings")]
    public float fadeInDuration = 0.3f;
    public float fadeOutDuration = 0.3f;
    public float appearDelay = 0f;
    public float disappearDelay = 0f;

    [Header("Scale Settings")]
    public bool useScaleEffect = true;
    public float hoverScaleMultiplier = 1.05f;
    public float clickScaleMultiplier = 0.95f;
    public float scaleDuration = 0.1f;

    [Header("Color Settings")]
    public bool useColorEffect = true;
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(0.9f, 0.9f, 0.9f, 1f);
    public Color clickColor = new Color(0.8f, 0.8f, 0.8f, 1f);

    [Header("Ease Curves")]
    public Ease fadeEase = Ease.OutQuad;
    public Ease scaleEase = Ease.OutBack;

    private CanvasGroup canvasGroup;
    private Button button;
    private Image buttonImage;
    private Text buttonText;
    private Vector3 originalScale;
    private bool isInitialized = false;

    private Tween currentFadeTween;
    private Tween currentScaleTween;

    [Header("Audio")]
    [SerializeField] private AudioClip HoverSound;
    [SerializeField] private AudioClip ClickSound;
    private AudioSource audioSource;

    void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized) return;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();
        buttonText = GetComponentInChildren<Text>();

        originalScale = transform.localScale;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
        }

        isInitialized = true;
    }

    void OnDestroy()
    {
        currentFadeTween?.Kill();
        currentScaleTween?.Kill();
    }

    public void ShowButton()
    {
        if (!isInitialized) Initialize();

        StopAllTweens();

        if (appearDelay > 0f)
        {
            currentFadeTween = DOVirtual.DelayedCall(appearDelay, () => PlayFadeAnimation(0f, 1f, fadeInDuration));
        }
        else
        {
            PlayFadeAnimation(0f, 1f, fadeInDuration);
        }
    }

    public void HideButton()
    {
        if (!isInitialized) Initialize();

        StopAllTweens();

        if (disappearDelay > 0f)
        {
            currentFadeTween = DOVirtual.DelayedCall(disappearDelay, () => PlayFadeAnimation(1f, 0f, fadeOutDuration));
        }
        else
        {
            PlayFadeAnimation(1f, 0f, fadeOutDuration);
        }
    }

    public void ShowButtonImmediate()
    {
        if (!isInitialized) Initialize();

        StopAllTweens();
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void HideButtonImmediate()
    {
        if (!isInitialized) Initialize();

        StopAllTweens();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void PlayFadeAnimation(float from, float to, float duration)
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        currentFadeTween = canvasGroup.DOFade(to, duration)
            .SetEase(fadeEase)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                if (to == 1f)
                {
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;
                }
            });
    }

    private void PlayScaleAnimation(Vector3 targetScale, float duration)
    {
        if (!useScaleEffect) return;

        currentScaleTween?.Kill();
        currentScaleTween = transform.DOScale(targetScale, duration)
            .SetEase(scaleEase)
            .SetUpdate(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && button.interactable)
        {
            PlayScaleAnimation(originalScale * hoverScaleMultiplier, scaleDuration);
        }

        if (audioSource != null && HoverSound != null)
        {
            audioSource.PlayOneShot(HoverSound);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (button != null && button.interactable)
        {
            PlayScaleAnimation(originalScale, scaleDuration);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && button.interactable)
        {
            PlayScaleAnimation(originalScale * clickScaleMultiplier, scaleDuration * 0.5f);
        }

        if (audioSource != null && HoverSound != null)
        {
            audioSource.PlayOneShot(ClickSound);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (button != null && button.interactable)
        {
            if (EventSystem.current.currentSelectedGameObject == gameObject)
            {
                PlayScaleAnimation(originalScale * hoverScaleMultiplier, scaleDuration);
            }
            else
            {
                PlayScaleAnimation(originalScale, scaleDuration);
            }
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (button != null && button.interactable)
        {
            PlayScaleAnimation(originalScale * hoverScaleMultiplier, scaleDuration);
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (button != null && button.interactable)
        {
            PlayScaleAnimation(originalScale, scaleDuration);
        }
    }

    public void OnScreenShown()
    {
        ShowButton();
    }

    public void OnScreenHidden()
    {
        HideButton();
    }

    public void OnScreenShownImmediate()
    {
        ShowButtonImmediate();
    }

    public void OnScreenHiddenImmediate()
    {
        HideButtonImmediate();
    }

    private void StopAllTweens()
    {
        currentFadeTween?.Kill();
        currentScaleTween?.Kill();
        StopAllCoroutines();
    }

    public void ResetState()
    {
        StopAllTweens();
        transform.localScale = originalScale;
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}