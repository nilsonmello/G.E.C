using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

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

    public TargetType targetType = TargetType.Tap;
    [SerializeField] public float holdTime = 0f;
    [SerializeField] public float requiredHoldTime = 1.0f;

    [Header("Sprites per lane")]
    public Sprite defaultSprite;
    public Sprite goodSprite;
    public Sprite perfectSprite;

    [Header("Fade Settings")]
    public float hitHangDuration = 5f;
    public float hitFadeDuration = 0.1f;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetImage = GetComponent<Image>();
        if (targetImage != null && defaultSprite != null)
            targetImage.sprite = defaultSprite;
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
        if (targetImage == null || judgmentLine == null || isHit || defaultSprite == null) return;

        float distanceToLine = Mathf.Abs(rectTransform.anchoredPosition.y - judgmentLine.anchoredPosition.y);
        Sprite newSprite = defaultSprite;

        if (distanceToLine <= judgmentZonePerfect && perfectSprite != null)
            newSprite = perfectSprite;
        else if (distanceToLine <= judgmentZoneGood && goodSprite != null)
            newSprite = goodSprite;
        else
            newSprite = defaultSprite;
        
        if (targetImage.sprite != newSprite)
            targetImage.sprite = newSprite;
    }

    IEnumerator FadeOutAndDestroy()
    {
        if (targetImage == null)
        {
            Destroy(gameObject);
            yield break;
        }

        yield return new WaitForSeconds(hitHangDuration); 

        float timer = 0f;
        Color startColor = targetImage.color;
        Color endColor = startColor;
        endColor.a = 0f; 

        while (timer < hitFadeDuration)
        {
            targetImage.color = Color.Lerp(startColor, endColor, timer / hitFadeDuration);
            timer += Time.deltaTime;
            yield return null; 
        }

        targetImage.color = endColor; 
        
        Destroy(gameObject);
    }

    public void ApplyNoteData(NoteData note, Sprite defaultSpr, Sprite goodSpr, Sprite perfectSpr)
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(note.width, note.height);
        speed = note.speed;
        judgmentZonePerfect = note.judgmentPerfect;
        judgmentZoneGood = note.judgmentGood;
        JudgementZoneMiss = note.judgmentMiss;
        requiredHoldTime = note.requiredHoldTime;
        if (!System.Enum.TryParse<TargetType>(note.type, true, out targetType))
            targetType = TargetType.Tap;
        if (note.horizontalAmplitude > 0) horizontalAmplitude = note.horizontalAmplitude;
        if (note.horizontalFrequency > 0) horizontalFrequency = note.horizontalFrequency;

        defaultSprite = defaultSpr;
        goodSprite = goodSpr;
        perfectSprite = perfectSpr;

        if (targetImage != null)
            targetImage.sprite = defaultSprite;
    }

    public void SetRequiredKey(KeyCode key)
    {
        requiredKey = key;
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

        if (targetImage != null && perfectSprite != null)
        {
            targetImage.sprite = perfectSprite; 
            
            if (defaultSprite != null)
                targetImage.sprite = defaultSprite;
        }

        ScoreManager.Instance?.AddScore(100);
        ScoreManager.Instance?.AddCombo();
        GameEvents.PerfectHit();
        ScoreManager.Instance?.AddHit();
        FindAnyObjectByType<InputManager>()?.RemoveActiveTarget(this);

        if (hitEffect) Instantiate(hitEffect, transform.position, Quaternion.identity);
        speed = 0;
        
        StartCoroutine(FadeOutAndDestroy());
    }

    private void Good()
    {
        isHit = true;
        if (targetImage != null && goodSprite != null)
        {
            targetImage.sprite = goodSprite; 
            
            if (defaultSprite != null)
                targetImage.sprite = defaultSprite;
        }

        ScoreManager.Instance?.AddScore(50);
        ScoreManager.Instance?.ResetCombo();
        ScoreManager.Instance?.AddHit();
        FindAnyObjectByType<InputManager>()?.RemoveActiveTarget(this);

        if (hitEffect) Instantiate(hitEffect, transform.position, Quaternion.identity);
        speed = 0;
        
        StartCoroutine(FadeOutAndDestroy());
    }

    private void Miss()
    {
        isHit = true;
        
        ScoreManager.Instance?.AddScore(0);
        ScoreManager.Instance?.ResetCombo(); 
        FindAnyObjectByType<InputManager>()?.RemoveActiveTarget(this);

        Destroy(gameObject, 0.2f);
    }
}