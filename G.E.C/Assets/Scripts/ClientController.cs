using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ClientController : MonoBehaviour
{

    [SerializeField] private Transform middleNpcPoint;
    [SerializeField] private Transform npcEndPoint;
    [SerializeField] private Rigidbody2D rb;
    private float followSpeed = 3f;
    [SerializeField] private int currentPoints = 0;
    public int requiredPoints;
    [SerializeField] private ScoreManager scoreManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (middleNpcPoint == null || npcEndPoint == null)
        {
            middleNpcPoint = GameObject.Find("SecondPoint").transform;
            npcEndPoint = GameObject.Find("ThirdPoint").transform;
        }

        if (scoreManager == null)
        {
            scoreManager = GameObject.FindAnyObjectByType<ScoreManager>();
        }
    }

    void FixedUpdate()
    {
        if (scoreManager.score < requiredPoints)
        {
            NpcEnter();
        }
        else
        {
            NpcExit();
        }


    }

    private void NpcEnter()
    {
        Vector2 targetPosition = middleNpcPoint.position;
        rb.MovePosition(Vector2.Lerp(rb.position, targetPosition, followSpeed * Time.fixedDeltaTime));
    }
    
    private void NpcExit()
    {
        Vector2 targetPosition = npcEndPoint.position;
        rb.MovePosition(Vector2.Lerp(rb.position, targetPosition, followSpeed * Time.fixedDeltaTime));

        if (Vector2.Distance(rb.position, targetPosition) < 0.1f)
        {
            Destroy(gameObject);
        }
    }
}
