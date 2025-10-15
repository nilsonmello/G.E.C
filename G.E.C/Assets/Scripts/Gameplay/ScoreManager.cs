using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    public float comboScaleFactor = 10f;
    private int score = 0;
    private int combo = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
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


    public float GetCurrentMultiplier()
    {
        return 1f + (combo / comboScaleFactor);
    }
}