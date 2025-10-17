using UnityEngine;

public class ParabolaMover : MonoBehaviour
{
    private Vector3 startPoint;
    private Vector3 endPoint;
    private float height;
    private float duration;

    [SerializeField] private GameObject prefabToSpawn;
    private bool hasSpawned = false;
    private float time;

    public void Initialize(Vector3 start, Vector3 end, float arcHeight, float moveDuration)
    {
        startPoint = start;
        endPoint = end;
        height = arcHeight;
        duration = moveDuration;
        time = 0f;
    }

    void FixedUpdate()
    {
        if (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            Vector3 pos = Vector3.Lerp(startPoint, endPoint, t);
            pos.y += height * 4f * (t - t * t);

            transform.position = pos;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnMouseEnter()
    {
        if (Time.timeScale == 0) return;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        bool isMouseMoving = Mathf.Abs(mouseX) > 0f || Mathf.Abs(mouseY) > 0f;

        if (!isMouseMoving)
            return;

        if (!hasSpawned)
        {
            hasSpawned = true;
            RegisterCut();
            Spawn();
        }

        Destroy(gameObject);
    }

    private void RegisterCut()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(100);
            ScoreManager.Instance.AddCombo();
        }
    }

    public void Spawn()
    {
        for (int i = 0; i < 2; i++)
        {
            Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
        }
    }
}
