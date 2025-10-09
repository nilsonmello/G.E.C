using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class NoteData
{
    public float time;
    public int laneIndex;
}

public class NoteGenerator : MonoBehaviour
{
    [Header("Configuração")]
    public float bpm = 120f;
    public float noteLeadTime = 2f;

    [Header("Prefabs e Referências")]
    public GameObject notePrefab;
    public Transform[] spawnPoints;
    public Transform[] hitAreas;

    [Header("Mapa da Música")]
    public TextAsset songMapFile;
    public List<NoteData> songMap = new List<NoteData>();

    private bool isGenerating = false;
    private Coroutine generationCoroutine;
    private float generationStartTime;

    void Start()
    {
        if (songMapFile != null)
        {
            LoadSongMap(songMapFile);
        }
        else if (songMap.Count == 0)
        {
            CreateSimplePattern();
        }
    }

    public void StartGeneration(float startTime = 0f)
    {
        if (isGenerating)
        {
            return;
        }

        isGenerating = true;
        generationStartTime = startTime > 0 ? startTime : Time.time;
        
        if (generationCoroutine != null)
            StopCoroutine(generationCoroutine);
            
        generationCoroutine = StartCoroutine(GenerateNotesCoroutine());
    }

    private IEnumerator GenerateNotesCoroutine()
    {
        int nextNoteIndex = 0;
        float startTime = generationStartTime;

        while (isGenerating && nextNoteIndex < songMap.Count)
        {
            float currentTime = Time.time - startTime;
            NoteData nextNote = songMap[nextNoteIndex];
            
            if (currentTime >= nextNote.time - noteLeadTime)
            {
                SpawnNote(nextNote, startTime);
                nextNoteIndex++;
                
                if (nextNoteIndex % 10 == 0)
                {
                    Debug.Log($"progress: {nextNoteIndex}/{songMap.Count} notes");
                }
            }
            
            yield return null;
        }

        isGenerating = false;
        Debug.Log($"music ended, total: {nextNoteIndex} notes spawned");
    }

    private void SpawnNote(NoteData noteData, float startTime)
    {
        if (notePrefab != null && spawnPoints.Length > noteData.laneIndex)
        {
            GameObject note = Instantiate(notePrefab, spawnPoints[noteData.laneIndex].position, Quaternion.identity);
            RhythmTarget target = note.GetComponent<RhythmTarget>();

            if (target != null && hitAreas.Length > noteData.laneIndex)
            {
                target.targetTime = startTime + noteData.time;
                target.hitArea = hitAreas[noteData.laneIndex];
            }
        }
    }

    public void CreateSimplePattern()
    {
        songMap.Clear();
        float beatInterval = 60f / bpm;
        float currentTime = 1f;

        for (int i = 0; i < 4; i++)
        {
            songMap.Add(new NoteData { 
                time = currentTime, 
                laneIndex = i 
            });
            currentTime += beatInterval;
        }

        for (int i = 0; i < 4; i++)
        {
            songMap.Add(new NoteData { 
                time = currentTime, 
                laneIndex = (i + 1) % 4 
            });
            currentTime += beatInterval;
        }

        Debug.Log($"simple pattern created: {songMap.Count} notes");
    }

    public void CreateAlternatingPattern(int totalNotes = 32)
    {
        songMap.Clear();
        float beatInterval = 60f / bpm;
        float currentTime = 1f;

        for (int i = 0; i < totalNotes; i++)
        {
            int laneIndex = i % 4;
            songMap.Add(new NoteData { 
                time = currentTime, 
                laneIndex = laneIndex 
            });
            currentTime += beatInterval;
        }

        Debug.Log($"pattern created: {songMap.Count} notes/dur: {currentTime:F1}s");
    }

    public void LoadSongMap(TextAsset mapFile)
    {
        songMap.Clear();
        
        if (mapFile == null)
        {
            Debug.LogError("archive not found");
            CreateSimplePattern();
            return;
        }

        string[] lines = mapFile.text.Split('\n');
        int loadedNotes = 0;
        
        foreach (string line in lines)
        {
            string cleanLine = line.Trim();
            
            if (string.IsNullOrEmpty(cleanLine) || cleanLine.StartsWith("//"))
                continue;
                
            string[] parts = cleanLine.Split(',');
            if (parts.Length >= 2)
            {
                try
                {
                    float time = float.Parse(parts[0]);
                    int lane = int.Parse(parts[1]);
                    
                    if (lane >= 0 && lane <= 3)
                    {
                        songMap.Add(new NoteData { time = time, laneIndex = lane });
                        loadedNotes++;
                    }
                    else
                    {
                        Debug.LogWarning($"invalid line: {lane}");
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"cant process line: '{cleanLine}' - {e.Message}");
                }
            }
        }
        
        if (loadedNotes == 0)
        {
            Debug.LogWarning("not a valid note on the map, generating normal pattern.");
            CreateSimplePattern();
        }
        else
        {
            Debug.Log($"map loaded: {loadedNotes}");
        }
    }

    public void StopGeneration()
    {
        isGenerating = false;
        if (generationCoroutine != null)
        {
            StopCoroutine(generationCoroutine);
            generationCoroutine = null;
        }
        Debug.Log("sttoped generation");
    }

    public void ClearAllNotes()
    {
        RhythmTarget[] targets = FindObjectsByType<RhythmTarget>(FindObjectsSortMode.None);
        foreach (RhythmTarget target in targets)
        {
            if (target != null)
                Destroy(target.gameObject);
        }
        Debug.Log($"{targets.Length} notes removed");
    }

    private string GetLaneKeyName(int laneIndex)
    {
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        System.Array.Sort(buttons, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
        
        if (laneIndex < buttons.Length && buttons[laneIndex] != null)
        {
            return buttons[laneIndex].activationKey.ToString();
        }
        
        return "Unknown";
    }
}