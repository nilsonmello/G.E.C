using UnityEngine;
using System.Collections;

public class TargetSpawner : MonoBehaviour
{
    public GameObject[] targetPrefabs;
    public RectTransform spawnPoint;
    public float spawnInterval = 2.5f;
    public RectTransform judgmentLine;

    [Header("Spawn Settings")]
    public float spawnY = 500f;
    public float[] lanePositionsX = { -200f, -60f, 60f, 200f };

    void Start()
    {
        spawnPoint = GetComponent<RectTransform>();
        if (judgmentLine == null)
        {
            Debug.LogError("JudgmentLine not find on the spawner");
        }
        StartCoroutine(SpawnTargets());
    }

    IEnumerator SpawnTargets()
    {
        while (true)
        {
            int randomIndex = Random.Range(0, targetPrefabs.Length);
            GameObject newTarget = Instantiate(targetPrefabs[randomIndex], transform);

            TargetController controller = newTarget.GetComponent<TargetController>();
            if (controller != null)
            {
                controller.judgmentLine = judgmentLine;
                KeyCode[] keys = { KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R };
                controller.SetRequiredKey(keys[randomIndex]);

                InputManager manager = FindAnyObjectByType<InputManager>();
                if (manager != null)
                {
                    manager.AddActiveTarget(controller);
                }
            }

            RectTransform targetRect = newTarget.GetComponent<RectTransform>();
            float laneX = lanePositionsX[randomIndex];
            targetRect.anchoredPosition = new Vector2(laneX, spawnY);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
