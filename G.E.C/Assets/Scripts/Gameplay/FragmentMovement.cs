using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))] 
public class RandomImpulse : MonoBehaviour
{
    private Rigidbody2D rb2D;
    private SpriteRenderer sr;
    public float baseImpulseForce = 10f; 
    public float destroyDelay = 3f;
    [Range(0f, 1f)] public float randomVariation = 0.2f;
    public bool useCompletelyRandomDirection = true;
    [Range(0f, 360f)] public float minAngle = 0f;
    [Range(0f, 360f)] public float maxAngle = 360f;

    private float _direction;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Sprite sprite, float direction = 0f)
    {
        if (sr != null)
        {
            sr.sprite = sprite;
        }
        _direction = direction;
    }

    void Start()
    {
        ApplyRandomImpulse();
        InitiateDelayedDestruction();
    }

    void ApplyRandomImpulse()
    {
        if (rb2D == null) return;

        float minFactor = 1f - randomVariation;
        float maxFactor = 1f + randomVariation;
        float randomFactor = Random.Range(minFactor, maxFactor);
        float forceMagnitude = baseImpulseForce * randomFactor;

        Vector2 impulseDirection;

        if (useCompletelyRandomDirection)
        {
            float randomAngle = Random.Range(minAngle, maxAngle);
            impulseDirection = AngleToVector2(randomAngle);
        }
        else
        {
            float yImpulse = 1f;
            float baseHorizontal = Mathf.Clamp(_direction, -1f, 1f);
            float xImpulse = baseHorizontal;
            impulseDirection = new Vector2(xImpulse, yImpulse).normalized;
        }

        Vector2 finalImpulse = impulseDirection * forceMagnitude;
        rb2D.AddForce(finalImpulse, ForceMode2D.Impulse);
    }

    private Vector2 AngleToVector2(float angle)
    {
        float angleRad = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
    }

    public void InitiateDelayedDestruction()
    {
        StartCoroutine(DestroyAfterDelay(gameObject, destroyDelay));
    }

    IEnumerator DestroyAfterDelay(GameObject objectToDestroy, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (objectToDestroy != null)
            Destroy(objectToDestroy);
    }
}