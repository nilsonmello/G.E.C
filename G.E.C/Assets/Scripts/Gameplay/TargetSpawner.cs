using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] targetPrefabs;

    [Header("Lanes and Spawn")]
    public float[] lanePositionsX = { -200f, -60f, 60f, 200f };
    public float spawnY = 500f;
    public RectTransform judgmentLine;

    [Header("Map")]
    public string mapFileName = "map1.json";

    private MapData currentMap;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        currentMap = MapLoader.LoadMap(mapFileName);

        if (currentMap == null)
        {
            Debug.LogError("fail to load map");
            return;
        }

        StartCoroutine(SpawnMap());
    }

    IEnumerator SpawnMap()
    {
        yield return new WaitForSeconds(currentMap.offset);

        if (audioSource != null && !string.IsNullOrEmpty(currentMap.song))
        {
            AudioClip clip = Resources.Load<AudioClip>(currentMap.song);
            if (clip != null)
            {
                audioSource.clip = clip;
                audioSource.Play();
            }
            else
            {
                Debug.LogError($"music not found '{currentMap.song}'");
            }
        }

        float startTime = Time.time;

        int noteIndex = 0;
        int eventIndex = 0;

        while (noteIndex < currentMap.notes.Count || (currentMap.events != null && eventIndex < currentMap.events.Count))
        {
            float elapsed = Time.time - startTime;

            if (noteIndex < currentMap.notes.Count)
            {
                NoteData note = currentMap.notes[noteIndex];
                if (elapsed >= note.time)
                {
                    SpawnTarget(note);
                    noteIndex++;
                }
            }

            if (currentMap.events != null && eventIndex < currentMap.events.Count)
            {
                EventData evt = currentMap.events[eventIndex];
                if (elapsed >= evt.time)
                {
                    HandleEvent(evt);
                    eventIndex++;
                }
            }

            yield return null;
        }
    }

    void SpawnTarget(NoteData note)
    {
        if (note.lane < 0 || note.lane >= lanePositionsX.Length) return;

        GameObject prefab = targetPrefabs[0];
        if (note.type == "Hold" && targetPrefabs.Length > 1)
            prefab = targetPrefabs[1];

        GameObject newTarget = Instantiate(prefab, transform);
        TargetController controller = newTarget.GetComponent<TargetController>();

        if (controller == null)
        {
            Debug.LogError("prefab needs a TargetController");
            Destroy(newTarget);
            return;
        }

        controller.judgmentLine = judgmentLine;

        if (note.width > 0 && note.height > 0)
            controller.ApplyNoteData(note);

        controller.SetRequiredKey(GetKeyFromLane(note.lane));

        RectTransform rect = controller.rectTransform;
        rect.anchoredPosition = new Vector2(lanePositionsX[note.lane], spawnY);

        InputManager manager = FindAnyObjectByType<InputManager>();
        if (manager != null)
            manager.AddActiveTarget(controller);
    }

    private void HandleEvent(EventData evt)
    {
        if (evt.type == "SpawnParabola")
        {
            ParabolaSpawner spawner = FindAnyObjectByType<ParabolaSpawner>();
            if (spawner != null)
            {
                spawner.height = evt.height;
                spawner.duration = evt.duration;
                spawner.SpawnObject();
            }
            else
            {
                Debug.LogError("no parabolaspawner found in scene.");
            }
        }
        else
        {
            Debug.LogWarning($"unknown event type: {evt.type}");
        }
    }

    KeyCode GetKeyFromLane(int lane)
    {
        KeyCode[] keys = { KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R };
        return keys[Mathf.Clamp(lane, 0, keys.Length - 1)];
    }
}