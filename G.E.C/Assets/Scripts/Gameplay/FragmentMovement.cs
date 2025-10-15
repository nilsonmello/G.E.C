using UnityEngine;
using System.Collections;

public class RandomImpulse : MonoBehaviour
{
    private Rigidbody2D rb2D;
    public float impulseForce = 10f;
    public float destroyDelay = 3f;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        ApplyRandomImpulse();
        InitiateDelayedDestruction();
    }

    void ApplyRandomImpulse()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        rb2D.AddForce(randomDirection * impulseForce, ForceMode2D.Impulse);
    }

    public void InitiateDelayedDestruction()
    {
        StartCoroutine(DestroyAfterDelay(gameObject, destroyDelay));
    }

    IEnumerator DestroyAfterDelay(GameObject objectToDestroy, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (objectToDestroy != null)
        {
            Destroy(objectToDestroy);
        }
    }
}