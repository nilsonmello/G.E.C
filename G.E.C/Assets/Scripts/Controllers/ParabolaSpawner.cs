using UnityEngine;

public class ParabolaSpawner : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public Transform startPoint;
    public Transform endPoint;
    public float height = 5f;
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
            mover.Initialize(startPoint.position, endPoint.position, height, duration);
        }
        else
        {
            Debug.LogError("prefab doesnt have parabolamover");
        }
    }
}