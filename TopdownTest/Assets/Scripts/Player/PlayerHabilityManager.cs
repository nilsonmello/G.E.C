using UnityEngine;
using System.Collections;

public class PlayerAbilityManager : MonoBehaviour
{
    [Header("Mark Settings")]
    [SerializeField] private float markDuration = 10f;
    [SerializeField] private float teleportOffset = 1.5f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float markRange = 10f;
    [SerializeField] private float minMarkDistance = 1.5f;

    private PlayerInputHandler input;
    private Transform markedTarget;
    private float markTimer;
    private bool hasMark;

    private void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
    }

    private void Update()
    {
        HandleInputs();
        UpdateMarkTimer();
    }

    private void HandleInputs()
    {
        if (input.AbilityMarkPressed)
            TryMarkTarget();

        if (input.AbilitySwapPressed)
            TrySwapWithMarked();

        if (input.AbilityTeleportPressed)
            TryTeleportNearMarked();
    }

    private void TryMarkTarget()
    {
        Transform closest = FindClosestEnemy();
        if (closest == null) return;

        if (hasMark && markedTarget == closest) return;

        markedTarget = closest;
        markTimer = markDuration;
        hasMark = true;
    }

    private void TrySwapWithMarked()
    {
        if (!hasMark || markedTarget == null) return;

        Vector3 playerPos = transform.position;
        transform.position = markedTarget.position;
        markedTarget.position = playerPos;

        ClearMark();
    }

    private void TryTeleportNearMarked()
    {
        if (!hasMark || markedTarget == null) return;

        Vector2 direction = (markedTarget.position - transform.position).normalized;
        Vector3 newPos = markedTarget.position - (Vector3)(direction * teleportOffset);
        transform.position = newPos;

        ClearMark();
    }

    private Transform FindClosestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, markRange, enemyLayer);
        float minDist = Mathf.Infinity;
        Transform closest = null;

        foreach (Collider2D e in enemies)
        {
            float dist = Vector2.Distance(transform.position, e.transform.position);

            if (dist > markRange)
                continue;

            if (dist < minDist)
            {
                minDist = dist;
                closest = e.transform;
            }
        }

        if (closest != null)
            Debug.DrawLine(transform.position, closest.position, Color.green, 0.5f);

        return closest;
    }

    private void UpdateMarkTimer()
    {
        if (!hasMark) return;

        markTimer -= Time.deltaTime;
        if (markTimer <= 0f)
            ClearMark();
    }

    public void MarkTarget(Transform target)
    {
        if (target == null) return;

        markedTarget = target;
        markTimer = markDuration;
        hasMark = true;
    }

    private void ClearMark()
    {
        hasMark = false;
        markedTarget = null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = hasMark ? Color.cyan : Color.gray;
        Gizmos.DrawWireSphere(transform.position, markRange);

        if (minMarkDistance > 0f)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, minMarkDistance);
        }

        if (markedTarget != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, markedTarget.position);
        }
    }
}
