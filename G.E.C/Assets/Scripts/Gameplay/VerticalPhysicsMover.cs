using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PolygonCollider2D))]
public class VerticalPhysicsMover : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private PolygonCollider2D polyCol;
    private Vector2 startPosition;

    private float desiredHeight;
    private float totalAirTime;
    private float calculatedGravity;
    private float initialVelocity;
    private bool hasSpawned = false;
    private IngredientData ingredientData;

    private Vector3 lastMousePosition;
    public float minMouseDelta = 0.1f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 90f;
    public bool randomizeRotationDirection = true;
    public float maxRandomRotationSpeed = 180f;
    private float currentRotationSpeed;

    [Header("VFX & Audio References")]
    public GameObject cutParticlePrefab;
    [SerializeField] private AudioClip CutSound; 


    public void Initialize(Vector2 start, float maxHeight, float airTime, IngredientData data)
    {
        startPosition = start;
        desiredHeight = maxHeight;
        totalAirTime = airTime;
        ingredientData = data;
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        polyCol = GetComponent<PolygonCollider2D>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = 0.2f;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX;

        SetupRotation();

        if (sr != null && ingredientData != null && ingredientData.wholeSprite != null)
        {
            sr.sprite = ingredientData.wholeSprite;
        }

        SetupPreciseCollider();

        CalculatePhysics();

        rb.gravityScale = calculatedGravity / Physics2D.gravity.magnitude;
        rb.AddForce(Vector2.up * initialVelocity * rb.mass, ForceMode2D.Impulse);

        lastMousePosition = Input.mousePosition;
    }

    private void SetupRotation()
    {
        if (randomizeRotationDirection)
        {
            currentRotationSpeed = Random.Range(-maxRandomRotationSpeed, maxRandomRotationSpeed);
        }
        else
        {
            currentRotationSpeed = rotationSpeed;
        }
    }

    private void SetupPreciseCollider()
    {
        if (polyCol != null && sr.sprite != null)
        {
            int pathCount = sr.sprite.GetPhysicsShapeCount();
            polyCol.pathCount = pathCount;
            
            List<Vector2> shapeVertices = new List<Vector2>();

            for (int i = 0; i < pathCount; i++)
            {
                shapeVertices.Clear();
                sr.sprite.GetPhysicsShape(i, shapeVertices);
                polyCol.SetPath(i, shapeVertices);
            }
        }
    }

    void CalculatePhysics()
    {
        float halfTime = totalAirTime / 2f;
        calculatedGravity = (2f * desiredHeight) / (halfTime * halfTime);
        initialVelocity = calculatedGravity * halfTime;
    }

    void Update()
    {
        if (transform.position.y < startPosition.y - 0.5f)
        {
            if (!hasSpawned && ScoreManager.Instance != null)
            {
            }
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (currentRotationSpeed != 0f)
        {
            float rotation = currentRotationSpeed * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation + rotation);
        }
    }

    void OnMouseOver()
    {
        if (Time.timeScale == 0 || hasSpawned) return;

        Vector3 currentMousePosition = Input.mousePosition;
        Vector3 mouseDelta = currentMousePosition - lastMousePosition;
        lastMousePosition = currentMousePosition;

        if (mouseDelta.magnitude < minMouseDelta)
            return;

        hasSpawned = true;
        
        if(polyCol != null) polyCol.enabled = false;

        RegisterCut();
        SpawnFragments();
        SpawnCutParticles(); 
        
        Destroy(gameObject); 
    }

    private void RegisterCut()
    {
        if (ScoreManager.Instance != null && ingredientData != null)
        {
            ScoreManager.Instance.AddScore((int)ingredientData.scoreValue);
            ScoreManager.Instance.AddHit();
        }

        if (CutSound != null)
        {
            Play2DSound(CutSound, 1.0f); 
        }
    }

    private void SpawnFragments()
    {
        if (ingredientData == null || ingredientData.fragmentPrefab == null)
        {
            return;
        }

        GameObject leftObj = Instantiate(ingredientData.fragmentPrefab, transform.position, Quaternion.identity);
        RandomImpulse leftImpulse = leftObj.GetComponent<RandomImpulse>();
        if (leftImpulse != null)
        {
            leftImpulse.Initialize(ingredientData.leftHalfSprite, -1f);
        }
        
        GameObject rightObj = Instantiate(ingredientData.fragmentPrefab, transform.position, Quaternion.identity);
        RandomImpulse rightImpulse = rightObj.GetComponent<RandomImpulse>();
        if (rightImpulse != null)
        {
            rightImpulse.Initialize(ingredientData.rightHalfSprite, 1f);
        }
    }
    
    private void SpawnCutParticles()
    {
        if (cutParticlePrefab == null || ingredientData == null)
        {
            return;
        }

        GameObject particleObj = Instantiate(cutParticlePrefab, transform.position, Quaternion.identity);
        
        ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();

        if (ps != null)
        {
            var main = ps.main;
            
            main.startColor = ingredientData.particleColor;
            
            ps.Play();
        }
    }

    public static void Play2DSound(AudioClip clip, float volume = 1.0f)
    {
        if (clip == null) return;

        GameObject tempGO = new GameObject("OneShotAudio");
        
        AudioSource audioSource = tempGO.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = volume;

        audioSource.spatialBlend = 0f; 
        
        audioSource.Play();
        
        Destroy(tempGO, clip.length);
    }
}