using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public class InputManager : MonoBehaviour
{
    public RectTransform judgmentLine;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    private int score = 0;
    private int combo = 0;
    private List<TargetController> activeTargets = new List<TargetController>();

    void Start()
    {
        if (judgmentLine == null)
        {
            Debug.LogError("JudgmentLine not found on inputManager");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) HandleInput(KeyCode.Q);
        if (Input.GetKeyDown(KeyCode.W)) HandleInput(KeyCode.W);
        if (Input.GetKeyDown(KeyCode.E)) HandleInput(KeyCode.E);
        if (Input.GetKeyDown(KeyCode.R)) HandleInput(KeyCode.R);
    }

    private void HandleInput(KeyCode key)
    {
        if (activeTargets.Count == 0)
        {
            return;
        }

        TargetController closestTarget = null;
        float minDistance = float.MaxValue;

        var validTargets = activeTargets.Where(t => t != null && !t.isHit).ToList();

        foreach (TargetController target in validTargets)
        {
            if (target.requiredKey == key && target.rectTransform != null && judgmentLine != null)
            {
                float distance = Mathf.Abs(target.rectTransform.anchoredPosition.y - judgmentLine.anchoredPosition.y);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestTarget = target;
                }
            }
        }

        if (closestTarget != null)
        {
            closestTarget.CheckHit();
        }
    }

    private void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void UpdateCombo()
    {
        if (comboText != null)
        {
            comboText.text = "Combo: " + combo;
        }
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
    }

    public void AddCombo()
    {
        combo++;
        UpdateCombo();
    }

    public void ResetCombo()
    {
        combo = 0;
        UpdateCombo();
    }

    public void AddActiveTarget(TargetController target)
    {
        if (target != null && !activeTargets.Contains(target))
        {
            activeTargets.Add(target);
        }
    }

    public void RemoveActiveTarget(TargetController target)
    {
        activeTargets.Remove(target);
    }
}