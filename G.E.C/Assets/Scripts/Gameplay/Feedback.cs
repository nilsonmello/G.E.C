using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(SpriteRenderer))]
public class Feedback : MonoBehaviour
{
    [Header("Input Settings")]
    public KeyCode key;

    [Header("Squash & Stretch")]
    public float squashScale = 0.85f;
    public float squashDuration = 0.1f;
    public float stretchDuration = 0.15f;
    public Ease squashEase = Ease.OutQuad;
    public Ease stretchEase = Ease.OutBack;

    [Header("Visual Flash")]
    public Color flashColor = Color.white;
    public float flashDuration = 0.05f;

    [Header("Punch Effects")]
    public Vector3 punchPosition = new Vector3(0, -0.1f, 0);
    public float punchPositionDuration = 0.15f;
    public Vector3 punchRotation = new Vector3(0, 0, 10f);
    public float punchRotationDuration = 0.2f;

    private Vector3 originalScale;
    private Color originalColor;
    private SpriteRenderer sr;
    private Tween currentTween;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        originalColor = sr.color;
    }

    void Update()
    {
        if (Input.GetKeyDown(key))
        {
            PlayPressFeedback();
        }

        if (Input.GetKeyUp(key))
        {
            PlayReleaseFeedback();
        }
    }

    void PlayPressFeedback()
    {
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        Sequence sequence = DOTween.Sequence();

        sequence.Append(transform.DOScale(originalScale * squashScale, squashDuration).SetEase(squashEase));

        sr.DOColor(flashColor, flashDuration)
          .SetLoops(2, LoopType.Yoyo)
          .SetEase(Ease.Linear);

        transform.DOPunchPosition(punchPosition, punchPositionDuration, 6, 0.5f);
        transform.DOPunchRotation(punchRotation, punchRotationDuration, 8, 0.5f);

        currentTween = sequence;
    }

    void PlayReleaseFeedback()
    {
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        Sequence sequence = DOTween.Sequence();

        sequence.Append(transform.DOScale(originalScale, stretchDuration).SetEase(stretchEase));

        sr.DOColor(originalColor, 0.1f);

        currentTween = sequence;
    }
}
