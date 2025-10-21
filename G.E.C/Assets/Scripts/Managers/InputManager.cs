using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public class InputManager : MonoBehaviour
{
    public RectTransform judgmentLine;

    private List<TargetController> activeTargets = new List<TargetController>();

    public int ActiveTargetCount => activeTargets.Count;

    void Update()
    {
        if (Time.timeScale == 0) return;
        
        HandleKey(KeyCode.Q);
        HandleKey(KeyCode.W);
        HandleKey(KeyCode.E);
        HandleKey(KeyCode.R);
    }

    private void HandleKey(KeyCode key)
    {
        if (Input.GetKeyDown(key)) HandlePressStart(key);
        if (Input.GetKey(key)) HandlePressHold(key);
        if (Input.GetKeyUp(key)) HandlePressRelease(key);
    }

    private void HandlePressStart(KeyCode key)
    {
        TargetController target = GetClosestTargetInZone(key);
        target?.OnPressStart();
    }

    private void HandlePressHold(KeyCode key)
    {
        TargetController target = GetClosestTargetInZone(key);
        target?.OnPressHold();
    }

    private void HandlePressRelease(KeyCode key)
    {
        TargetController target = GetClosestTargetInZone(key);
        target?.OnPressRelease();
    }

    private TargetController GetClosestTargetInZone(KeyCode key)
    {
        var validTargets = activeTargets
            .Where(t => t != null && !t.isHit && t.requiredKey == key)
            .ToList();

        if (validTargets.Count == 0) return null;

        TargetController closest = null;
        float minDistance = float.MaxValue;

        foreach (var t in validTargets)
        {
            float dist = Mathf.Abs(t.rectTransform.anchoredPosition.y - judgmentLine.anchoredPosition.y);
            if (dist < minDistance && dist <= t.judgmentZoneGood)
            {
                minDistance = dist;
                closest = t;
            }
        }

        return closest;
    }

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