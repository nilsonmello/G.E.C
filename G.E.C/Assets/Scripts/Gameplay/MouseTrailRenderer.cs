using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(TrailRenderer))]
public class MouseTrailRenderer : MonoBehaviour
{
    private TrailRenderer trail;
    private Camera mainCamera;
    [Header("Activation Settings")]
    public int activationMouseButton = 0;
    public float minMovementDelta = 0.01f;
    private Vector3 lastWorldPosition;

    void Awake()
    {
        trail = GetComponent<TrailRenderer>();
        mainCamera = Camera.main;

        trail.emitting = false;

        if (mainCamera == null)
        {

        }
    }

    void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main; 
            
            if (mainCamera == null)
            {
                trail.emitting = false; 
                return;
            }
        }

        Vector3 mouseScreenPosition = Input.mousePosition;
        mouseScreenPosition.z = 10f; 
        
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);
        
        mouseWorldPosition.z = transform.position.z; 

        float movementDelta = Vector3.Distance(mouseWorldPosition, lastWorldPosition);

        if (movementDelta >= minMovementDelta)
        {
            transform.position = mouseWorldPosition;
            
            if (!trail.emitting)
            {
                trail.Clear();
                trail.emitting = true;
            }

            lastWorldPosition = mouseWorldPosition;
        }
        else
        {
            trail.emitting = false;
        }
    }
}