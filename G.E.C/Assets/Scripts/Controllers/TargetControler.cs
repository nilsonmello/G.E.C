using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum TargetType
{
    Tap,
    Hold
}

public class TargetController : MonoBehaviour
{
    [HideInInspector] public RectTransform rectTransform;
    public KeyCode requiredKey;

    [Header("Movement Settings")]
    public float speed = 200f;
    public float horizontalAmplitude = 50f;
    public float horizontalFrequency = 2f;
    private float initialX;
    private float spawnTime;

    [Header("Judgment Settings")]
    public float judgmentZonePerfect = 20f;
    public float judgmentZoneGood = 50f;
    public float JudgementZoneMiss = 400f;
    public RectTransform judgmentLine;
    public GameObject hitEffect;

    [HideInInspector] public bool isHit = false;
    [HideInInspector] public bool inputLocked = false;

    private Image targetImage;
    private Color originalColor = Color.white;

    private readonly Color perfectColor = new Color(1f, 0f, 1f, 1f);
    private readonly Color goodColor = new Color(1f, 0.5f, 0.8f, 1f);
    private readonly Color missColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    public TargetType targetType = TargetType.Tap;

    [SerializeField] public float holdTime = 0f;
    [SerializeField] public float requiredHoldTime = 1.0f;

    public TextMeshProUGUI keyText;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetImage = GetComponent<Image>();

        if (targetImage != null)
            targetImage.color = originalColor;
    }

    public void InitializePosition()
    {
        initialX = rectTransform.anchoredPosition.x;
        spawnTime = Time.time;
    }

    void Update()
    {
        if (isHit || rectTransform == null) return;

        Vector2 newPos = rectTransform.anchoredPosition;
        newPos += Vector2.down * speed * Time.deltaTime;

        float horizontalOffset = Mathf.Sin((Time.time - spawnTime) * horizontalFrequency) * horizontalAmplitude;
        newPos.x = initialX + horizontalOffset;

        rectTransform.anchoredPosition = newPos;

        UpdateVisualIndicator();
        CheckMissCondition();
    }

    private void CheckMissCondition()
    {
        if (judgmentLine == null) return;

        float yTarget = rectTransform.anchoredPosition.y;
        float yLine = judgmentLine.anchoredPosition.y;

        if (yTarget < yLine - judgmentZoneGood && !inputLocked)
            inputLocked = true;

        if (yTarget < yLine - JudgementZoneMiss)
            Miss();
    }

    private void UpdateVisualIndicator()
    {
        if (targetImage == null || judgmentLine == null || isHit) return;

        float distanceToLine = Mathf.Abs(rectTransform.anchoredPosition.y - judgmentLine.anchoredPosition.y);
        Color newColor = originalColor;

        if (distanceToLine <= judgmentZonePerfect)
            newColor = perfectColor;
        else if (distanceToLine <= judgmentZoneGood)
            newColor = goodColor;

        targetImage.color = newColor;
    }

    public void ApplyNoteData(NoteData note)
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        rectTransform.sizeDelta = new Vector2(note.width, note.height);
        speed = note.speed;
        judgmentZonePerfect = note.judgmentPerfect;
        judgmentZoneGood = note.judgmentGood;
        JudgementZoneMiss = note.judgmentMiss;
        requiredHoldTime = note.requiredHoldTime;

        if (!System.Enum.TryParse<TargetType>(note.type, true, out targetType))
            targetType = TargetType.Tap;

        if (keyText != null)
            keyText.text = KeyToString(requiredKey);

        if (note.horizontalAmplitude > 0) horizontalAmplitude = note.horizontalAmplitude;
        if (note.horizontalFrequency > 0) horizontalFrequency = note.horizontalFrequency;
    }

    public void SetRequiredKey(KeyCode key)
    {
        requiredKey = key;

        if (targetImage != null)
        {
            originalColor = GetColorForKey(key);
            targetImage.color = originalColor;
        }

        if (keyText != null)
            keyText.text = KeyToString(key);
    }

    private string KeyToString(KeyCode key)
    {
        return key switch
        {
            KeyCode.Q => "Q",
            KeyCode.W => "W",
            KeyCode.E => "E",
            KeyCode.R => "R",
            _ => key.ToString()
        };
    }

    private Color GetColorForKey(KeyCode key)
    {
        return key switch
        {
            KeyCode.Q => Color.red,
            KeyCode.W => Color.blue,
            KeyCode.E => Color.green,
            KeyCode.R => Color.yellow,
            _ => Color.white
        };
    }

    public void OnPressStart()
    {
        if (targetType == TargetType.Tap)
            CheckHit();
        else if (targetType == TargetType.Hold)
            holdTime = 0f;
    }

    public void OnPressHold()
    {
        if (targetType == TargetType.Hold && !isHit)
            holdTime += Time.deltaTime;
    }

    public void OnPressRelease()
    {
        if (targetType == TargetType.Hold && !isHit && judgmentLine != null)
        {
            float distanceToLine = Mathf.Abs(rectTransform.anchoredPosition.y - judgmentLine.anchoredPosition.y);

            if (holdTime >= requiredHoldTime)
            {
                if (distanceToLine <= judgmentZonePerfect)
                    Perfect();
                else if (distanceToLine <= judgmentZoneGood)
                    Good();
                else
                    Miss();
            }
            else
            {
                Good();
            }
        }
    }

    public void CheckHit()
    {
        if (isHit || inputLocked || judgmentLine == null) return;

        float distanceToLine = Mathf.Abs(rectTransform.anchoredPosition.y - judgmentLine.anchoredPosition.y);

        if (distanceToLine > judgmentZoneGood) return;

        if (distanceToLine <= judgmentZonePerfect)
            Perfect();
        else
            Good();
    }

    private void Perfect()
    {
        isHit = true;
        if (targetImage != null) targetImage.color = perfectColor;

        ScoreManager.Instance?.AddScore(100);
        ScoreManager.Instance?.AddCombo();

        var inputManager = FindAnyObjectByType<InputManager>();
        inputManager?.RemoveActiveTarget(this);

        if (hitEffect)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        speed = 0;
    }

    private void Good()
    {
        isHit = true;
        if (targetImage != null) targetImage.color = goodColor;

        ScoreManager.Instance?.AddScore(50);
        ScoreManager.Instance?.ResetCombo();

        var inputManager = FindAnyObjectByType<InputManager>();
        inputManager?.RemoveActiveTarget(this);

        if (hitEffect)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        speed = 0;
    }

    private void Miss()
    {
        isHit = true;
        if (targetImage != null) targetImage.color = missColor;

        ScoreManager.Instance?.AddScore(0);
        ScoreManager.Instance?.ResetCombo();

        var inputManager = FindAnyObjectByType<InputManager>();
        inputManager?.RemoveActiveTarget(this);

        Destroy(gameObject, 0.2f);
    }
}
