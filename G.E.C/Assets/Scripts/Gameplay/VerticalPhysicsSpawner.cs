using UnityEngine;
using System.Collections.Generic;

public class VerticalPhysicsSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private Transform spawnPoint;

    [Header("Ingredient Data")]
    public List<IngredientData> possibleIngredients = new List<IngredientData>();

    [Header("Motion Settings")]
    public float maxHeight = 9f;
    public float totalAirTime = 2.5f;
    public float randomHeightOffset = 1f;
    public float randomTimeOffset = 0.3f;

    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Y))
        // {
        //     SpawnObject();
        // }
    }

    public void SpawnObject()
    {
        if (possibleIngredients.Count == 0 || prefabToSpawn == null)
        {
            return;
        }

        IngredientData data = possibleIngredients[Random.Range(0, possibleIngredients.Count)];

        GameObject obj = Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);

        VerticalPhysicsMover mover = obj.GetComponent<VerticalPhysicsMover>();
        if (mover != null)
        {
            float height = maxHeight + Random.Range(-randomHeightOffset, randomHeightOffset);
            float time = totalAirTime + Random.Range(-randomTimeOffset, randomTimeOffset);

            mover.Initialize(spawnPoint.position, height, time, data); 
        }
    }
}