using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyAI : MonoBehaviour
{
    [Header("AI Settings")]
    public float moveSpeed = 2f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public float attackDamage = 10f;

    [Header("Debug")]
    public Color attackColor = Color.red;
    public float attackColorDuration = 0.2f;

    private Transform player;
    private EnemyHealth enemyHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private float lastAttackTime = 0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        enemyHealth = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (enemyHealth == null || enemyHealth.IsStunned()) return;
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > attackRange)
            MoveTowardsPlayer();
        else
            TryAttack();
    }

    private void MoveTowardsPlayer()
    {
        if (enemyHealth.IsStunned()) return;

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    private void TryAttack()
    {
        if (Time.time - lastAttackTime < attackCooldown) return;

        lastAttackTime = Time.time;
        rb.linearVelocity = Vector2.zero;

        if (sr != null)
            StartCoroutine(AttackColorFlash());

        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();
        PlayerAbilityManager abilityManager = player.GetComponent<PlayerAbilityManager>();

        if (playerCombat != null && playerCombat.IsParrying())
        {
            if (enemyHealth != null)
            {
                enemyHealth.ApplyStun(player.position, enemyHealth.knockbackForce);

                if (abilityManager != null)
                    abilityManager.MarkTarget(transform);
            }
        }
        else
        {
            if (playerCombat != null)
                playerCombat.TakeDamage(attackDamage, transform.position);
        }
    }

    private IEnumerator AttackColorFlash()
    {
        Color original = sr.color;
        sr.color = attackColor;
        yield return new WaitForSeconds(attackColorDuration);
        sr.color = original;
    }
}
