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
    public float speed = 200f;
    public float judgmentZonePerfect = 20f;
    public float judgmentZoneGood = 50f;
    public float JudgementZoneMiss = 400f;
    public RectTransform judgmentLine;
    public GameObject hitEffect;
    [HideInInspector] public bool isHit = false;
    [HideInInspector] public bool inputLocked = false;

    private Image targetImage;
    private Color originalColor = Color.white;

    private Color perfectColor = new Color(1f, 0f, 1f, 1f);
    private Color goodColor = new Color(1f, 0.5f, 0.8f, 1f);
    private Color missColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    public TargetType targetType = TargetType.Tap;

    [SerializeField] public float holdTime = 0f;
    [SerializeField] public float requiredHoldTime = 1.0f;

    public TextMeshProUGUI keyText;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetImage = GetComponent<Image>();

        if (targetImage == null)
            Debug.LogError("target needs a image component");

        if (targetImage != null)
            targetImage.color = originalColor;
    }

    void Update()
    {
        if (!isHit && rectTransform != null)
        {
            rectTransform.anchoredPosition += Vector2.down * speed * Time.deltaTime;
            UpdateVisualIndicator();

            if (judgmentLine != null)
            {
                float yTarget = rectTransform.anchoredPosition.y;
                float yLine = judgmentLine.anchoredPosition.y;

                if (yTarget < yLine - judgmentZoneGood && !inputLocked)
                    inputLocked = true;

                if (yTarget < yLine - JudgementZoneMiss)
                    Miss();
            }
        }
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
        
        // CORREÇÃO: Converter string para enum de forma segura
        if (!System.Enum.TryParse<TargetType>(note.type, true, out targetType))
        {
            targetType = TargetType.Tap; // Valor padrão se a conversão falhar
        }

        if (keyText != null)
            keyText.text = KeyToString(requiredKey);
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

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(100);
            ScoreManager.Instance.AddCombo();
        }

        var inputManager = FindAnyObjectByType<InputManager>();
        if (inputManager != null)
            inputManager.RemoveActiveTarget(this);

        if (hitEffect)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        Destroy(gameObject, 0.2f);
    }

    private void Good()
    {
        isHit = true;
        if (targetImage != null) targetImage.color = goodColor;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(50);
            ScoreManager.Instance.ResetCombo();
        }

        var inputManager = FindAnyObjectByType<InputManager>();
        if (inputManager != null)
            inputManager.RemoveActiveTarget(this);

        if (hitEffect)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        Destroy(gameObject, 0.2f);
    }

    private void Miss()
    {
        isHit = true;
        if (targetImage != null) targetImage.color = missColor;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(0);
            ScoreManager.Instance.ResetCombo();
        }

        var inputManager = FindAnyObjectByType<InputManager>();
        if (inputManager != null)
            inputManager.RemoveActiveTarget(this);

        Destroy(gameObject, 0.2f);
    }
}