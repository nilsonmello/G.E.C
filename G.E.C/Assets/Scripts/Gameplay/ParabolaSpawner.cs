using UnityEngine;

public class ParabolaSpawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    public float height = 5f;
    [SerializeField] private float heightRandomOffset = 2f;
    public float duration = 1f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            SpawnObject();
        }
    }

    public void SpawnObject()
    {
        GameObject obj = Instantiate(prefabToSpawn, startPoint.position, Quaternion.identity);

        ParabolaMover mover = obj.GetComponent<ParabolaMover>();
        if (mover != null)
        {
            float randomHeight = height + Random.Range(-heightRandomOffset, heightRandomOffset);

            mover.Initialize(startPoint.position, endPoint.position, randomHeight, duration);
        }
    }
}