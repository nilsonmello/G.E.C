using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyLayer;

    [Header("Aim Settings")]
    public float controllerDeadzone = 0.2f;

    [Header("Attack Lunge Settings")]
    public float attackLungeForce = 3f;
    public float attackLungeDuration = 0.15f;
    public bool enableAttackLunge = true;

    [Header("Charged Attack Settings")]
    [SerializeField] private float chargedAttackDuration = 0.5f;
    [SerializeField] private float chargedDamageMultiplier = 2f;
    [SerializeField] private int EnergyCostChargedAttack = 20;

    [Header("Energy Settings")]
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private float energyRechargeDelay = 2f;
    [SerializeField] private float energyRechargeRate = 10f;

    [Header("Lock-On Settings")]
    [SerializeField] private float lockOnMaxDistance = 10f;

    [Header("Parry Settings")]
    public float parryWindow = 0.3f;
    private bool isParrying = false;

    private PlayerInputHandler inputHandler;
    private PlayerMovement playerMovement;
    private PlayerController playerController;
    private Rigidbody2D rb;
    private Camera mainCamera;
    private Gamepad currentGamepad;

    private bool canAttack = true;
    private bool isLunging = false;
    private Vector2 aimDirection = Vector2.down;
    private Vector2 lastMousePosition;

    private float holdTime = 0f;
    private int energy;
    private float lastEnergyUseTime = 0f;

    private bool isLockOnActive = false;
    private Transform lockedTarget;

    public Vector2 AimDirection => aimDirection;
    public bool IsLunging => isLunging;
    public int Energy => energy;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        playerMovement = GetComponent<PlayerMovement>();
        playerController = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;

        energy = maxEnergy;
    }

    private void Start()
    {
        if (Mouse.current != null)
            lastMousePosition = Mouse.current.position.ReadValue();
    }

    private void Update()
    {
        if (playerMovement.IsDashing || isLunging) return;

        HandleLockOnInput();
        UpdateAimDirection();
        HandleAttack();
        HandleHoldCharge();
        HandleChargeAttack();
        RecoverEnergy();

        if (inputHandler.ParryPressed)
            StartCoroutine(DoParry());
    }

    private void HandleLockOnInput()
    {
        if (inputHandler.LockOnPressed)
        {
            if (isLockOnActive)
            {
                isLockOnActive = false;
                lockedTarget = null;
            }
            else
            {
                Transform target = FindClosestEnemy();
                if (target != null)
                {
                    isLockOnActive = true;
                    lockedTarget = target;
                }
            }
        }
    }

    private Transform FindClosestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, lockOnMaxDistance, enemyLayer);
        Transform closest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = enemy.transform;
            }
        }

        return closest;
    }

    private void UpdateAimDirection()
    {
        if (playerController.UsingMouseAim)
        {
            isLockOnActive = false;
            lockedTarget = null;
            UpdateMouseAim();
        }
        else
        {
            if (isLockOnActive)
            {
                Transform closest = FindClosestEnemy();
                if (closest != null && Vector2.Distance(transform.position, closest.position) <= lockOnMaxDistance)
                {
                    lockedTarget = closest;
                    aimDirection = (lockedTarget.position - transform.position).normalized;
                }
                else
                {
                    isLockOnActive = false;
                    lockedTarget = null;
                    UpdateControllerAim();
                }
            }
            else
            {
                UpdateControllerAim();
            }
        }

        if (aimDirection == Vector2.zero)
            aimDirection = Vector2.down;
    }

    private void UpdateMouseAim()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldMousePosition = mainCamera.ScreenToWorldPoint(mousePosition);
        aimDirection = (worldMousePosition - (Vector2)transform.position).normalized;
        lastMousePosition = mousePosition;
    }

    private void UpdateControllerAim()
    {
        Vector2 aimInput = inputHandler.AimInput;

        if (aimInput.magnitude > controllerDeadzone)
            aimDirection = aimInput.normalized;
        else if (inputHandler.MoveInput != Vector2.zero)
            aimDirection = inputHandler.MoveInput.normalized;
    }

    private void HandleAttack()
    {
        if (inputHandler.AttackPressed && canAttack)
        {
            StartCoroutine(PerformAttack(attackDamage));
            holdTime = 0f;
        }
    }

    private void HandleChargeAttack()
    {
        if (inputHandler.AttackReleased && canAttack)
        {
            StartCoroutine(PerformChargedAttack(attackDamage));
            holdTime = 0f;
        }
    }

    private void HandleHoldCharge()
    {
        if (inputHandler.AttackHeld)
            holdTime += Time.deltaTime;
    }

    private IEnumerator PerformAttack(float damage)
    {
        canAttack = false;

        Vector2 attackPosition = (Vector2)transform.position + aimDirection * attackRange;

        if (enableAttackLunge)
            StartCoroutine(PerformAttackLunge(attackLungeForce, 1f));

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPosition, attackRange * 0.5f, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damage, (Vector2)transform.position);
        }

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    private IEnumerator PerformChargedAttack(float baseDamage)
    {
        if (energy < EnergyCostChargedAttack)
            yield break;

        canAttack = false;
        energy -= EnergyCostChargedAttack;
        lastEnergyUseTime = Time.time;

        float damage = baseDamage * chargedDamageMultiplier;
        float elapsed = 0f;

        if (enableAttackLunge)
            StartCoroutine(PerformAttackLunge(attackLungeForce, 2f));

        while (elapsed < chargedAttackDuration)
        {
            Vector2 attackPosition = (Vector2)transform.position + aimDirection * attackRange;
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPosition, attackRange * 0.5f, enemyLayer);

            foreach (Collider2D enemy in hitEnemies)
            {
                EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                    enemyHealth.TakeDamage(damage * Time.deltaTime, (Vector2)transform.position);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    private IEnumerator PerformAttackLunge(float impulse, float modifier)
    {
        isLunging = true;
        rb.linearVelocity = aimDirection * impulse * modifier;
        yield return new WaitForSeconds(attackLungeDuration);

        if (!playerMovement.IsDashing)
            rb.linearVelocity = Vector2.zero;

        isLunging = false;
    }

    public void UpdateCurrentGamepad()
    {
        currentGamepad = Gamepad.current;
    }

    private void RecoverEnergy()
    {
        if (Time.time - lastEnergyUseTime >= energyRechargeDelay && energy < maxEnergy)
        {
            energy += Mathf.CeilToInt(energyRechargeRate * Time.deltaTime);
            if (energy > maxEnergy) energy = maxEnergy;
        }
    }

    private IEnumerator DoParry()
    {
        isParrying = true;
        yield return new WaitForSeconds(parryWindow);
        isParrying = false;
    }

    public bool IsParrying() => isParrying;

    public void TakeDamage(float damage, Vector2 origin)
    {
        Debug.Log($"damage: {damage}");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, aimDirection * attackRange);
        Gizmos.DrawWireSphere((Vector2)transform.position + aimDirection * attackRange, attackRange * 0.5f);
    }
}
