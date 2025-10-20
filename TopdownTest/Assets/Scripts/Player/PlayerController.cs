using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Control Settings")]
    public float mouseSensitivity = 1f;

    private PlayerInputHandler inputHandler;
    private PlayerCombat playerCombat;
    
    private bool usingMouseAim = true;
    private float lastControllerInputTime = 0f;
    private float lastMouseInputTime = 0f;

    public bool UsingMouseAim => usingMouseAim;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        playerCombat = GetComponent<PlayerCombat>();
    }

    private void Update()
    {
        DetectActiveInputMethod();
    }

    private void DetectActiveInputMethod()
    {
        if (inputHandler.AimInput.magnitude > playerCombat.controllerDeadzone)
        {
            lastControllerInputTime = Time.time;
            usingMouseAim = false;
            playerCombat.UpdateCurrentGamepad();
            return;
        }
        
        if (Mouse.current != null)
        {
            float mouseDeltaSqr = Mouse.current.delta.ReadValue().sqrMagnitude;
            if (mouseDeltaSqr > mouseSensitivity * mouseSensitivity)
            {
                lastMouseInputTime = Time.time;
                usingMouseAim = true;
                return;
            }
            
            if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
            {
                 lastMouseInputTime = Time.time;
                 usingMouseAim = true;
                 return;
            }
        }
        
        if (inputHandler.MoveInput.magnitude > 0.1f)
        {
            if (Time.time - lastControllerInputTime > 2f)
            {
                usingMouseAim = true;
            }
        }
        
        if (Time.time - lastMouseInputTime < Time.time - lastControllerInputTime)
        {
            usingMouseAim = true;
        }
        else
        {
            usingMouseAim = false;
            playerCombat.UpdateCurrentGamepad();
        }
    }

    public void ForceInputMethod(bool useMouse)
    {
        usingMouseAim = useMouse;
        if (useMouse)
        {
            lastMouseInputTime = Time.time;
        }
        else
        {
            lastControllerInputTime = Time.time;
            playerCombat.UpdateCurrentGamepad();
        }
    }
}