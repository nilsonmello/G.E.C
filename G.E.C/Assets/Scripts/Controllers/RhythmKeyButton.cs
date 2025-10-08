using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class RhythmKeyButton : MonoBehaviour
{
    [Header ("button to activate")]
    public KeyCode activationKey;
    
    [Header("perfect and good timing")]
    public float perfectTime = 0.1f;
    public float goodTime = 0.2f;
    
    [Header("button events")]
    public UnityEvent onPress;
    public UnityEvent onRelease;
    public UnityEvent onPerfectHit;
    public UnityEvent onGoodHit;
    public UnityEvent onMiss;
    
    [Header ("check button bool and targets list")]
    private bool isPressed = false;
    private List<RhythmTarget> targetsInRange = new List<RhythmTarget>();

    private void Start()
    {
        Debug.Log($"Checked button: {activationKey} em X: {transform.position.x}");
    }

    private void Update()
    {
        //if can press the button and is pressing the activation key
        if (!isPressed && Input.GetKeyDown(activationKey))
        {
            //invoke event to press and find the closest target on the line
            isPressed = true;
            onPress?.Invoke();
            Debug.Log($"🎹 {activationKey} Pressed - Targets: {targetsInRange.Count}");
            FindClosestTargetAndHit();
        }
        //if released, invoke on release event
        if (isPressed && Input.GetKeyUp(activationKey))
        {
            isPressed = false;
            onRelease?.Invoke();
        }
    }

    private void FindClosestTargetAndHit()
    {
        //if theres no targets
        if (targetsInRange.Count == 0)
        {
            //invoke onmiss and return
            onMiss?.Invoke();
            Debug.Log($"{activationKey}: there is no target in the area");
            return;
        }

        RhythmTarget bestTarget = null;
        float bestAccuracy = Mathf.Infinity;

        foreach (RhythmTarget target in targetsInRange)
        {
            if (target != null && target.CanBeHit())
            {
                float accuracy = Mathf.Abs(Time.time - target.targetTime);
                if (accuracy < bestAccuracy)
                {
                    bestAccuracy = accuracy;
                    bestTarget = target;
                }
            }
        }

        if (bestTarget != null)
        {
            EvaluateHit(bestAccuracy, bestTarget);
        }
        else
        {
            onMiss?.Invoke();
            Debug.Log($"{activationKey}: no valid target");
        }
    }

    private void EvaluateHit(float accuracy, RhythmTarget target)
    {
        if (accuracy <= perfectTime)
        {
            onPerfectHit?.Invoke();
            Debug.Log($"{activationKey}: Perfect! {accuracy:F3}s");
            target.Hit(RhythmHitType.Perfect);
        }
        else if (accuracy <= goodTime)
        {
            onGoodHit?.Invoke();
            Debug.Log($"{activationKey}: Good! {accuracy:F3}s");
            target.Hit(RhythmHitType.Good);
        }
        else
        {
            onMiss?.Invoke();
            Debug.Log($"{activationKey}: Wrong time! {accuracy:F3}s");
            target.Hit(RhythmHitType.Miss);
        }
    }

    public void AddTarget(RhythmTarget target)
    {
        if (!targetsInRange.Contains(target))
        {
            targetsInRange.Add(target);
            Debug.Log($"Target added to {activationKey} - Total: {targetsInRange.Count}");
        }
    }

    public void RemoveTarget(RhythmTarget target)
    {
        if (targetsInRange.Contains(target))
        {
            targetsInRange.Remove(target);
        }
    }
}