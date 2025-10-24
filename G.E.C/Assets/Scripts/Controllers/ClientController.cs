using UnityEngine;
using DG.Tweening;
using UnityEngine.SocialPlatforms.Impl;

[RequireComponent(typeof(SpriteRenderer))]
public class ClientController : MonoBehaviour
{
    [Header("Movement References")]
    [SerializeField] private Transform middleNpcPoint;
    [SerializeField] private Transform npcEndPoint;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Movement Settings")]
    [SerializeField] private float followSpeed = 3f;
    public int requiredPoints;

    [Header("Feedback Settings")]
    public float punchPower = 0.015f;
    public float punchDuration = 0.15f;
    public float tiltAngle = 3f;
    public float tiltDuration = 0.25f;
    public float flashIntensity = 1.2f;
    public float flashDuration = 0.05f;

    private Tween currentTween;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (middleNpcPoint == null || npcEndPoint == null)
        {
            middleNpcPoint = GameObject.Find("SecondPoint")?.transform;
            npcEndPoint = GameObject.Find("ThirdPoint")?.transform;
        }

        if (scoreManager == null)
            scoreManager = GameObject.FindAnyObjectByType<ScoreManager>();

        GameEvents.OnPerfectHit += HandlePerfectHit;
    }

    void OnDestroy()
    {
        GameEvents.OnPerfectHit -= HandlePerfectHit;
    }

    void FixedUpdate()
    {
        if (scoreManager == null) return;

        if (scoreManager.score < requiredPoints)
            NpcEnter();
        else
            NpcExit();
    }

    private void HandlePerfectHit()
    {
        ReactToPerfect();
    }

    private void ReactToPerfect()
    {

        transform.DOKill();
        spriteRenderer.DOKill();

        transform.DOPunchPosition(Vector3.up * punchPower, punchDuration, 2, 0.7f);

        transform.DOPunchRotation(new Vector3(0, 0, tiltAngle), tiltDuration, 3, 0.8f);

        if (spriteRenderer != null)
        {
            Color originalColor = spriteRenderer.color;
            Color flashColor = originalColor * flashIntensity;
            spriteRenderer.DOColor(flashColor, flashDuration)
                .SetLoops(2, LoopType.Yoyo)
                .OnComplete(() => spriteRenderer.color = originalColor);
        }
    }

    private void NpcEnter()
    {
        Vector2 targetPosition = middleNpcPoint.position;
        rb.MovePosition(Vector2.Lerp(rb.position, targetPosition, followSpeed * Time.fixedDeltaTime));
    }

    private void NpcExit()
    {
        Vector2 targetPosition = npcEndPoint.position;
        rb.MovePosition(Vector2.Lerp(rb.position, targetPosition, followSpeed * Time.fixedDeltaTime));

        if (Vector2.Distance(rb.position, targetPosition) < 0.1f)
            Destroy(gameObject);
    }
}
