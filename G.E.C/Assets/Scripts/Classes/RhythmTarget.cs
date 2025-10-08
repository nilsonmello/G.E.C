using UnityEngine;

public class RhythmTarget : MonoBehaviour
{
    public float targetTime;
    public float approachSpeed = 5f;
    public Transform hitArea;

    private bool wasHit = false;
    private RhythmManager rhythmManager;
    private RhythmKeyButton laneButton;

    private void Start()
    {
        rhythmManager = FindAnyObjectByType<RhythmManager>();
        FindLaneButton();
    }

    private void FindLaneButton()
    {
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        
        float targetX = transform.position.x;
        RhythmKeyButton closestButton = null;
        float closestDistance = Mathf.Infinity;

        foreach (RhythmKeyButton button in buttons)
        {
            float distance = Mathf.Abs(button.transform.position.x - targetX);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestButton = button;
            }
        }

        laneButton = closestButton;
        
        if (laneButton != null)
        {
            Debug.Log($"Target connected to the button {laneButton.activationKey} (Distance: {closestDistance:F2})");
        }
        else
        {
            Debug.LogError($"There's no button to the target: {targetX}");
        }
    }

    private void Update()
    {
        MoveTowardsHitArea();
        CheckIfMissed();
    }

    private void MoveTowardsHitArea()
    {
        if (hitArea != null && !wasHit)
        {
            Vector3 targetPosition = new Vector3(
                hitArea.position.x,
                hitArea.position.y,
                transform.position.z
            );
            
            transform.position = Vector3.MoveTowards(
                transform.position, 
                targetPosition, 
                approachSpeed * Time.deltaTime
            );
        }
    }

    private void CheckIfMissed()
    {
        if (!wasHit && rhythmManager != null && Time.time > targetTime + rhythmManager.missThreshold)
        {
            rhythmManager.RegisterMiss();
            if (laneButton != null)
            {
                laneButton.RemoveTarget(this);
            }
            Destroy(gameObject);
        }
    }

    public void Hit(RhythmHitType hitType)
    {
        if (wasHit) return;
        
        wasHit = true;
        
        if (rhythmManager != null)
        {
            rhythmManager.RegisterHit(hitType);
        }
        
        if (laneButton != null)
        {
            laneButton.RemoveTarget(this);
        }
        
        ShowHitEffect(hitType);
        Destroy(gameObject, 0.5f);
    }

    public bool CanBeHit()
    {
        return !wasHit && gameObject.activeInHierarchy;
    }

    private void ShowHitEffect(RhythmHitType hitType)
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            switch (hitType)
            {
                case RhythmHitType.Perfect:
                    spriteRenderer.color = Color.green;
                    break;
                case RhythmHitType.Good:
                    spriteRenderer.color = Color.yellow;
                    break;
                case RhythmHitType.Miss:
                    spriteRenderer.color = Color.red;
                    break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HitArea") && laneButton != null)
        {
            laneButton.AddTarget(this);
            Debug.Log($"Target collided to the button area {laneButton.activationKey}");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("HitArea") && laneButton != null)
        {
            laneButton.RemoveTarget(this);
        }
    }
}