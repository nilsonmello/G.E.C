using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    
    [Header("Dash Settings")]
    public float dashForce = 10f;
    public float dashDuration = 0.2f;
    public int maxDashCharges = 2;
    public float dashCooldown = 1f;
    public bool resetChargesOnStart = true;

    [Header("Events")]
    public UnityEvent<int> OnDashChargesChanged;
    public UnityEvent<float> OnDashCooldownStarted;
    public UnityEvent OnDashPerformed;

    private Rigidbody2D rb;
    private PlayerInputHandler inputHandler;
    private PlayerCombat playerCombat;
    
    private bool isDashing = false;
    private int currentDashCharges;
    private bool isRecharging = false;
    private float dashCooldownTimer = 0f;

    public bool IsDashing => isDashing;
    public int CurrentDashCharges => currentDashCharges;
    public int MaxDashCharges => maxDashCharges;
    public float DashCooldownProgress => isRecharging ? (dashCooldownTimer / dashCooldown) : 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputHandler = GetComponent<PlayerInputHandler>();
        playerCombat = GetComponent<PlayerCombat>();
    }

    private void Start()
    {
        if (resetChargesOnStart)
        {
            currentDashCharges = maxDashCharges;
        }
        else
        {
            currentDashCharges = Mathf.Clamp(currentDashCharges, 0, maxDashCharges);
        }
        
        OnDashChargesChanged?.Invoke(currentDashCharges);
    }

    private void Update()
    {
        if (isDashing) return;

        HandleDashInput();
        UpdateDashCooldown();
    }

    private void FixedUpdate()
    {
        if (isDashing || playerCombat.IsLunging) return;
        
        rb.linearVelocity = new Vector2(inputHandler.MoveInput.x, inputHandler.MoveInput.y) * moveSpeed;
    }

    private void HandleDashInput()
    {
        if (inputHandler.DashPressed)
        {
            inputHandler.ConsumeDashInput();
            
            if (currentDashCharges > 0 && inputHandler.MoveInput != Vector2.zero)
            {
                StartCoroutine(PerformDash());
            }
        }
    }

    private IEnumerator PerformDash()
    {
        isDashing = true;
        currentDashCharges--;
        OnDashChargesChanged?.Invoke(currentDashCharges);
        OnDashPerformed?.Invoke();

        Vector2 dashDirection = inputHandler.MoveInput.normalized;
        rb.linearVelocity = dashDirection * dashForce;
        
        yield return new WaitForSeconds(dashDuration);
        
        rb.linearVelocity = Vector2.zero;
        isDashing = false;

        if (currentDashCharges < maxDashCharges && !isRecharging)
        {
            StartDashCooldown();
        }
    }

    private void StartDashCooldown()
    {
        isRecharging = true;
        dashCooldownTimer = dashCooldown;
        OnDashCooldownStarted?.Invoke(dashCooldown);
    }

    private void UpdateDashCooldown()
    {
        if (!isRecharging) return;

        dashCooldownTimer -= Time.deltaTime;

        if (dashCooldownTimer <= 0f)
        {
            CompleteDashRecharge();
        }
    }

    private void CompleteDashRecharge()
    {
        currentDashCharges++;
        OnDashChargesChanged?.Invoke(currentDashCharges);

        if (currentDashCharges < maxDashCharges)
        {
            StartDashCooldown();
        }
        else
        {
            isRecharging = false;
            dashCooldownTimer = 0f;
        }
    }

    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void AddDashCharge(int amount = 1)
    {
        currentDashCharges = Mathf.Clamp(currentDashCharges + amount, 0, maxDashCharges);
        OnDashChargesChanged?.Invoke(currentDashCharges);
        
        if (currentDashCharges < maxDashCharges && !isRecharging)
        {
            StartDashCooldown();
        }
    }

    public void SetDashCharges(int charges)
    {
        int previousCharges = currentDashCharges;
        currentDashCharges = Mathf.Clamp(charges, 0, maxDashCharges);
        OnDashChargesChanged?.Invoke(currentDashCharges);

        if (currentDashCharges < maxDashCharges && !isRecharging)
        {
            StartDashCooldown();
        }
        else if (currentDashCharges == maxDashCharges)
        {
            isRecharging = false;
            dashCooldownTimer = 0f;
        }
    }

    public void ResetDashCharges()
    {
        currentDashCharges = maxDashCharges;
        isRecharging = false;
        dashCooldownTimer = 0f;
        OnDashChargesChanged?.Invoke(currentDashCharges);
    }

    public void ModifyDashSettings(float newDashForce, float newDashDuration, int newMaxCharges, float newCooldown)
    {
        dashForce = newDashForce;
        dashDuration = newDashDuration;
        
        int oldMaxCharges = maxDashCharges;
        maxDashCharges = newMaxCharges;
        dashCooldown = newCooldown;

        if (maxDashCharges > oldMaxCharges)
        {
            currentDashCharges += (maxDashCharges - oldMaxCharges);
        }
        else if (maxDashCharges < oldMaxCharges)
        {
            currentDashCharges = Mathf.Min(currentDashCharges, maxDashCharges);
        }

        if (currentDashCharges < maxDashCharges && !isRecharging)
        {
            StartDashCooldown();
        }
        else if (currentDashCharges == maxDashCharges)
        {
            isRecharging = false;
            dashCooldownTimer = 0f;
        }

        OnDashChargesChanged?.Invoke(currentDashCharges);
    }

    public void SetDashCooldown(float newCooldown)
    {
        dashCooldown = newCooldown;
        if (isRecharging)
        {
            dashCooldownTimer = Mathf.Min(dashCooldownTimer, dashCooldown);
        }
    }

    public void SetMaxDashCharges(int newMaxCharges)
    {
        int oldMaxCharges = maxDashCharges;
        maxDashCharges = newMaxCharges;

        if (maxDashCharges > oldMaxCharges)
        {
            currentDashCharges += (maxDashCharges - oldMaxCharges);
        }
        else if (maxDashCharges < oldMaxCharges)
        {
            currentDashCharges = Mathf.Min(currentDashCharges, maxDashCharges);
        }

        if (currentDashCharges < maxDashCharges && !isRecharging)
        {
            StartDashCooldown();
        }
        else if (currentDashCharges == maxDashCharges)
        {
            isRecharging = false;
            dashCooldownTimer = 0f;
        }

        OnDashChargesChanged?.Invoke(currentDashCharges);
    }

    public void RefillAllDashCharges()
    {
        ResetDashCharges();
    }

    public bool CanDash()
    {
        return currentDashCharges > 0 && !isDashing && inputHandler.MoveInput != Vector2.zero;
    }

    public void ForceDash(Vector2 direction)
    {
        if (currentDashCharges > 0 && !isDashing)
        {
            StartCoroutine(PerformForcedDash(direction));
        }
    }

    private IEnumerator PerformForcedDash(Vector2 direction)
    {
        isDashing = true;
        currentDashCharges--;
        OnDashChargesChanged?.Invoke(currentDashCharges);
        OnDashPerformed?.Invoke();

        rb.linearVelocity = direction.normalized * dashForce;
        
        yield return new WaitForSeconds(dashDuration);
        
        rb.linearVelocity = Vector2.zero;
        isDashing = false;

        if (currentDashCharges < maxDashCharges && !isRecharging)
        {
            StartDashCooldown();
        }
    }

    public bool IsRecharging()
    {
        return isRecharging;
    }

    public float GetRemainingCooldownTime()
    {
        return isRecharging ? dashCooldownTimer : 0f;
    }
}