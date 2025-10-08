using UnityEngine;

public class AutoMusicStarter : MonoBehaviour
{
    public KeyCode startKey = KeyCode.Space;
    private bool hasStarted = false;

    void Start()
    {
        DisplayConfiguredKeys();
    }

    void Update()
    {
        if (!hasStarted && Input.GetKeyDown(startKey))
        {
            StartMusic();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha1)) SpawnSingleNote(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SpawnSingleNote(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SpawnSingleNote(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SpawnSingleNote(3);
    }

    void DisplayConfiguredKeys()
    {
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        System.Array.Sort(buttons, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
        
        for (int i = 0; i < buttons.Length; i++)
        {
            Debug.Log($"🎹 Line {i}: {buttons[i].activationKey}");
        }
    }

    void StartMusic()
    {
        hasStarted = true;
        
        NoteGenerator generator = FindAnyObjectByType<NoteGenerator>();
        RhythmManager manager = FindAnyObjectByType<RhythmManager>();
        
        if (generator != null)
        {
            generator.StartGeneration();
            Debug.Log("🎵 music started");
        }
        
        if (manager != null)
        {
            manager.StartGame();
        }
    }
    
    void SpawnSingleNote(int laneIndex)
    {
        NoteGenerator generator = FindAnyObjectByType<NoteGenerator>();
        if (generator != null && generator.notePrefab != null && 
            generator.spawnPoints.Length > laneIndex && generator.hitAreas.Length > laneIndex)
        {
            GameObject note = Instantiate(generator.notePrefab, generator.spawnPoints[laneIndex].position, Quaternion.identity);
            RhythmTarget target = note.GetComponent<RhythmTarget>();
            
            if (target != null)
            {
                target.targetTime = Time.time + 2f;
                target.hitArea = generator.hitAreas[laneIndex];
            }
        }
    }
    
    string GetLaneKeyName(int laneIndex)
    {
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        System.Array.Sort(buttons, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
        
        if (laneIndex < buttons.Length)
        {
            return buttons[laneIndex].activationKey.ToString();
        }
        
        return "Unknown";
    }
}