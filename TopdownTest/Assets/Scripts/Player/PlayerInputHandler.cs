using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("Movement & Look")]
    public InputActionReference moveAction;
    public InputActionReference dashAction;
    public InputActionReference attackAction;
    public InputActionReference aimAction;
    public InputActionReference lockOnAction;

    [Header("Ability Actions")]
    public InputActionReference abilityMarkAction;
    public InputActionReference abilitySwapAction;
    public InputActionReference abilityTeleportAction;

    [Header("Parry Action")]
    public InputActionReference parryAction;

    public Vector2 MoveInput { get; private set; }
    public Vector2 AimInput { get; private set; }

    public bool DashPressed { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool AttackReleased { get; private set; }
    public bool AttackHeld { get; private set; }
    public bool LockOnPressed { get; private set; }

    public bool AbilityMarkPressed { get; private set; }
    public bool AbilitySwapPressed { get; private set; }
    public bool AbilityTeleportPressed { get; private set; }

    public bool ParryPressed { get; private set; }

    private void OnEnable()
    {
        moveAction.action.Enable();
        dashAction.action.Enable();
        attackAction.action.Enable();
        aimAction.action.Enable();
        if (lockOnAction != null) lockOnAction.action.Enable();

        if (abilityMarkAction != null) abilityMarkAction.action.Enable();
        if (abilitySwapAction != null) abilitySwapAction.action.Enable();
        if (abilityTeleportAction != null) abilityTeleportAction.action.Enable();

        if (parryAction != null) parryAction.action.Enable();

        dashAction.action.performed += OnDashPerformed;

        attackAction.action.started += OnAttackStarted;
        attackAction.action.canceled += OnAttackCanceled;

        if (lockOnAction != null) lockOnAction.action.performed += OnLockOnPerformed;

        if (abilityMarkAction != null) abilityMarkAction.action.performed += ctx => AbilityMarkPressed = true;
        if (abilitySwapAction != null) abilitySwapAction.action.performed += ctx => AbilitySwapPressed = true;
        if (abilityTeleportAction != null) abilityTeleportAction.action.performed += ctx => AbilityTeleportPressed = true;

        if (parryAction != null) parryAction.action.performed += ctx => ParryPressed = true;
    }

    private void OnDisable()
    {
        dashAction.action.performed -= OnDashPerformed;
        attackAction.action.started -= OnAttackStarted;
        attackAction.action.canceled -= OnAttackCanceled;
        if (lockOnAction != null) lockOnAction.action.performed -= OnLockOnPerformed;
        if (parryAction != null) parryAction.action.performed -= ctx => ParryPressed = true;

        moveAction.action.Disable();
        dashAction.action.Disable();
        attackAction.action.Disable();
        aimAction.action.Disable();
        if (lockOnAction != null) lockOnAction.action.Disable();

        if (abilityMarkAction != null) abilityMarkAction.action.Disable();
        if (abilitySwapAction != null) abilitySwapAction.action.Disable();
        if (abilityTeleportAction != null) abilityTeleportAction.action.Disable();
        if (parryAction != null) parryAction.action.Disable();
    }

    private void Update()
    {
        MoveInput = moveAction.action.ReadValue<Vector2>();
        AimInput = aimAction.action.ReadValue<Vector2>();
    }

    private void LateUpdate()
    {
        DashPressed = false;
        AttackPressed = false;
        AttackReleased = false;
        LockOnPressed = false;
        AbilityMarkPressed = false;
        AbilitySwapPressed = false;
        AbilityTeleportPressed = false;
        ParryPressed = false;
    }

    private void OnDashPerformed(InputAction.CallbackContext context) => DashPressed = true;
    private void OnAttackStarted(InputAction.CallbackContext context) { AttackHeld = true; AttackPressed = true; }
    private void OnAttackCanceled(InputAction.CallbackContext context) { AttackHeld = false; AttackReleased = true; }
    private void OnLockOnPerformed(InputAction.CallbackContext context) => LockOnPressed = true;

    public void ConsumeDashInput() => DashPressed = false;
}
