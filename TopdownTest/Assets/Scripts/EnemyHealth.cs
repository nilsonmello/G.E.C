using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float health = 100f;

    [Header("Knockback Settings")]
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;

    [Header("Stun Settings")]
    public float stunDuration = 1f;
    private bool isStunned = false;

    [Header("Visual Feedback")]
    public Color damageColor = Color.red;
    public float flashDuration = 0.1f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private bool isKnockedBack = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        health = maxHealth;

        rb.linearDamping = 4f;
        rb.gravityScale = 0f;
    }

    public void TakeDamage(float damage, Vector2 knockbackOrigin)
    {
        if (health <= 0) return;

        health -= damage;

        if (!isKnockedBack && knockbackForce > 0)
            StartCoroutine(ApplyKnockback(knockbackOrigin));

        if (spriteRenderer != null)
            StartCoroutine(FlashDamage());

        if (health <= 0)
            Die();
    }

    private IEnumerator ApplyKnockback(Vector2 origin)
    {
        isKnockedBack = true;

        Vector2 direction = ((Vector2)transform.position - origin).normalized;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        rb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }

    private IEnumerator FlashDamage()
    {
        spriteRenderer.color = damageColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    public void ApplyStun(Vector2 origin, float force)
    {
        if (isStunned) return; 
        StartCoroutine(StunCoroutine(origin, force));
    }

    private IEnumerator StunCoroutine(Vector2 origin, float force)
    {
        isStunned = true;

        rb.linearVelocity = Vector2.zero;
        Vector2 direction = ((Vector2)transform.position - origin).normalized;
        rb.AddForce(direction * force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(stunDuration);

        rb.linearVelocity = Vector2.zero;
        isStunned = false;
    }

    public bool IsStunned()
    {
        return isStunned;
    }
}
