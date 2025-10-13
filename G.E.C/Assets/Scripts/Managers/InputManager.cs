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
            Debug.LogError("JudgmentLine not found on inputManager");
    }

    void Update()
    {
        HandleKey(KeyCode.Q);
        HandleKey(KeyCode.W);
        HandleKey(KeyCode.E);
        HandleKey(KeyCode.R);
    }

    private void HandleKey(KeyCode key)
    {
        if (Input.GetKeyDown(key))
        {
            HandlePressStart(key);
        }

        if (Input.GetKey(key))
        {
            HandlePressHold(key);
        }

        if (Input.GetKeyUp(key))
        {
            HandlePressRelease(key);
        }
    }

    private void HandlePressStart(KeyCode key)
    {
        TargetController target = GetClosestTarget(key);
        if (target != null)
        {
            target.OnPressStart();
        }
    }

    private void HandlePressHold(KeyCode key)
    {
        TargetController target = GetClosestTarget(key);
        if (target != null)
        {
            target.OnPressHold();
        }
    }

    private void HandlePressRelease(KeyCode key)
    {
        TargetController target = GetClosestTarget(key);
        if (target != null)
        {
            target.OnPressRelease();
        }
    }

    private TargetController GetClosestTarget(KeyCode key)
    {
        if (activeTargets.Count == 0) return null;

        var validTargets = activeTargets.Where(t => t != null && !t.isHit && t.requiredKey == key).ToList();
        if (validTargets.Count == 0) return null;

        TargetController closest = null;
        float minDistance = float.MaxValue;

        foreach (var t in validTargets)
        {
            float dist = Mathf.Abs(t.rectTransform.anchoredPosition.y - judgmentLine.anchoredPosition.y);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = t;
            }
        }

        return closest;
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

    private void UpdateScore() => scoreText.text = "Score: " + score;
    private void UpdateCombo() => comboText.text = "Combo: " + combo;

    public void AddActiveTarget(TargetController target)
    {
        if (target != null && !activeTargets.Contains(target))
            activeTargets.Add(target);
    }

    public void RemoveActiveTarget(TargetController target)
    {
        activeTargets.Remove(target);
    }
}
