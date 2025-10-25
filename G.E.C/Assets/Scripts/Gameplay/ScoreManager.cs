using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    public float comboScaleFactor = 10f;
    
    public int score = 0;
    private int combo = 0;
    private int maxCombo = 0; 

    private int totalTargets = 0;
    private int totalHits = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void IncrementTotalTargets()
    {
        totalTargets++;
    }

    public void AddHit()
    {
        totalHits++;
        AddCombo();
    }
    
    public void AddMiss()
    {
        ResetCombo();
    }
    

    public void AddScore(int basePoints)
    {
        float multiplier = 1f + (combo / comboScaleFactor);
        int totalPoints = Mathf.RoundToInt(basePoints * multiplier);
        score += totalPoints;
        UpdateUI();
    }

    public void AddCombo()
    {
        combo++;
        if (combo > maxCombo)
            maxCombo = combo;
        UpdateUI();
    }

    public void ResetCombo()
    {
        combo = 0;
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score:N0}";

        if (comboText != null)
            comboText.text = $"Combo: {combo}";
    }
    
    public int GetScore() => score;
    public int GetCombo() => combo;
    public int GetMaxCombo() => maxCombo;
    public int GetTotalTargets() => totalTargets;
    public int GetTotalHits() => totalHits;

    public float GetCurrentMultiplier()
    {
        return 1f + (combo / comboScaleFactor);
    }
}