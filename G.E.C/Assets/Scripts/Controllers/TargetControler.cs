using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public enum TargetType
{
    Tap,
    Hold
}

public class TargetController : MonoBehaviour
{
    public KeyCode requiredKey;
    public float speed = 150f;
    public float judgmentZonePerfect = 50f;
    public float judgmentZoneGood = 150f;
    public float JudgementZoneMiss = 400f;
    public RectTransform judgmentLine;
    public GameObject hitEffect;
    [HideInInspector] public bool isHit = false;
    [HideInInspector] public bool inputLocked = false;
    [HideInInspector] public RectTransform rectTransform;

    private Image targetImage;
    private Color originalColor = Color.white;

    private Color perfectColor = new Color(1f, 0f, 1f, 1f);
    private Color goodColor = new Color(1f, 0.5f, 0.8f, 1f);
    private Color missColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public TargetType targetType = TargetType.Tap;

    [SerializeField] private float holdTime = 0f;
    [SerializeField] private float requiredHoldTime = 1.0f; 
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        targetImage = GetComponent<Image>();
        if (targetImage == null)
        {
            Debug.LogError("target needs an image component");
            return;
        }

        Color fallbackColor = new Color(originalColor.r, originalColor.g, originalColor.b, 1f);
        targetImage.color = fallbackColor;

        if (judgmentLine == null)
        {
            Debug.LogError("JudgmentLine not found");
        }
    }

    void Update()
    {
        if (!isHit)
        {
            rectTransform.anchoredPosition += Vector2.down * speed * Time.deltaTime;
            UpdateVisualIndicator();

            if (judgmentLine != null)
            {
                float yTarget = rectTransform.anchoredPosition.y;
                float yLine = judgmentLine.anchoredPosition.y;

                if (yTarget < yLine - judgmentZoneGood && !inputLocked)
                {
                    inputLocked = true;
                }

                if (yTarget < yLine - JudgementZoneMiss)
                {
                    Miss();
                }
            }
        }
    }

    private void UpdateVisualIndicator()
    {
        if (targetImage == null || judgmentLine == null || isHit) return;

        float yTarget = rectTransform.anchoredPosition.y;
        float yLine = judgmentLine.anchoredPosition.y;
        float distanceToLine = Mathf.Abs(yTarget - yLine);

        Color newColor = new Color(originalColor.r, originalColor.g, originalColor.b, 1f);

        if (distanceToLine <= judgmentZonePerfect)
        {
            newColor = perfectColor;
        }
        else if (distanceToLine <= judgmentZoneGood)
        {
            newColor = goodColor;
        }

        targetImage.color = newColor;
    }

    public void CheckHit()
    {
        if (isHit || inputLocked || judgmentLine == null) return;

        float yTarget = rectTransform.anchoredPosition.y;
        float yLine = judgmentLine.anchoredPosition.y;
        float distanceToLine = Mathf.Abs(yTarget - yLine);

        if (distanceToLine > 300f) return;

        if (distanceToLine <= judgmentZonePerfect)
            Perfect();
        else if (distanceToLine <= judgmentZoneGood)
            Good();
        else
            Miss();
    }

    private void Perfect()
    {
        isHit = true;
        if (targetImage != null)
            targetImage.color = perfectColor;

        InputManager manager = FindAnyObjectByType<InputManager>();
        if (manager != null)
        {
            manager.RemoveActiveTarget(this);
            manager.AddScore(100);
            manager.AddCombo();
        }
        if (hitEffect) Instantiate(hitEffect, transform.position, Quaternion.identity);

        Destroy(gameObject, 0.2f);
    }

    private void Good()
    {
        isHit = true;
        if (targetImage != null)
            targetImage.color = goodColor;

        InputManager manager = FindAnyObjectByType<InputManager>();
        if (manager != null)
        {
            manager.RemoveActiveTarget(this);
            manager.AddScore(50);
            manager.ResetCombo();
        }
        if (hitEffect) Instantiate(hitEffect, transform.position, Quaternion.identity);

        Destroy(gameObject, 0.2f);
    }

    private void Miss()
    {
        isHit = true;
        if (targetImage != null)
            targetImage.color = missColor;

        InputManager manager = FindAnyObjectByType<InputManager>();
        if (manager != null)
        {
            manager.RemoveActiveTarget(this);
            manager.AddScore(0);
            manager.ResetCombo();
        }

        Destroy(gameObject, 0.2f);
    }

    public void SetRequiredKey(KeyCode key)
    {
        requiredKey = key;
        if (targetImage != null)
        {
            originalColor = GetColorForKey(key);
            Color appliedColor = new Color(originalColor.r, originalColor.g, originalColor.b, 1f);
            targetImage.color = appliedColor;
        }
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
        {
            CheckHit();
        }
        else if (targetType == TargetType.Hold)
        {
            holdTime = 0f;
            Debug.Log("holding" + requiredKey);
        }
    }

    public void OnPressHold()
    {
        if (targetType == TargetType.Hold && !isHit)
        {
            holdTime += Time.deltaTime;
        }
    }

    public void OnPressRelease()
    {
        if (targetType == TargetType.Hold && !isHit)
        {
            if (judgmentLine == null) return;

            float yTarget = rectTransform.anchoredPosition.y;
            float yLine = judgmentLine.anchoredPosition.y;
            float distanceToLine = Mathf.Abs(yTarget - yLine);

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

            Debug.Log("holded for: " + holdTime);
        }
    }
}
