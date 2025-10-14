using Unity.VisualScripting;
using UnityEngine;

public class ParabolaMover : MonoBehaviour
{
    private Vector3 startPoint;
    private Vector3 endPoint;
    private float height;
    private float duration;
    public GameObject prefabToSpawn;
    public bool hasSpawned = false;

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
        if (!hasSpawned)
        {
            hasSpawned = true;
            Spawn();
        }

        Destroy(gameObject);
    }
    
    public void Spawn()
    {
        for(int i = 0; i < 2; i++)
        {

            Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
        }
    }
}