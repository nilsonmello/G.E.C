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
    public float bpm = 120f;
    public GameObject notePrefab;
    public Transform[] spawnPoints;
    public Transform[] hitAreas;
    
    public List<NoteData> notePattern = new List<NoteData>();

    private RhythmManager rhythmManager;
    private float startTime;
    private int nextNoteIndex = 0;
    private bool isGenerating = false;

    private void Start()
    {
        rhythmManager = FindAnyObjectByType<RhythmManager>();
        CreateSimpleAlternatingPattern();
    }

    private void CreateSimpleAlternatingPattern()
    {
        notePattern.Clear();
        
        float beatInterval = 60f / bpm;
        float currentTime = 2f;

        for (int i = 0; i < 16; i++)
        {
            int laneIndex = i % 4;
            
            notePattern.Add(new NoteData { 
                time = currentTime, 
                laneIndex = laneIndex 
            });
            
            currentTime += beatInterval;
        }

        Debug.Log($"Pattern created: {notePattern.Count} notes");
        Debug.Log($"Sequence: Line 0 → Line 1 → Line 2 → Line 3 ...");
        Debug.Log($"BPM: {bpm} | Intervalo: {beatInterval:F2}s");
    }

    public void StartGeneration()
    {
        startTime = Time.time;
        nextNoteIndex = 0;
        isGenerating = true;
        StartCoroutine(GenerateNotesCoroutine());
    }

    private IEnumerator GenerateNotesCoroutine()
    {
        while (isGenerating && nextNoteIndex < notePattern.Count)
        {
            float currentTime = Time.time - startTime;
            NoteData nextNote = notePattern[nextNoteIndex];
            
            if (currentTime >= nextNote.time - 2f)
            {
                SpawnNote(nextNote);
                nextNoteIndex++;
            }
            
            yield return null;
        }

        Debug.Log("Music Ended");
    }

    private void SpawnNote(NoteData noteData)
    {
        if (notePrefab != null && spawnPoints.Length > noteData.laneIndex)
        {
            GameObject note = Instantiate(notePrefab, spawnPoints[noteData.laneIndex].position, Quaternion.identity);
            RhythmTarget target = note.GetComponent<RhythmTarget>();

            if (target != null && hitAreas.Length > noteData.laneIndex)
            {
                target.targetTime = startTime + noteData.time;
                target.hitArea = hitAreas[noteData.laneIndex];
                
                string laneKey = GetLaneKeyName(noteData.laneIndex);
                Debug.Log($"Spawn: Lane {noteData.laneIndex} ({laneKey}) in time {noteData.time:F2}s");
            }
        }
    }

    private string GetLaneKeyName(int laneIndex)
    {
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        
        System.Array.Sort(buttons, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
        
        if (laneIndex < buttons.Length)
        {
            return buttons[laneIndex].activationKey.ToString();
        }
        
        return "Unknown";
    }

    public void StopGeneration()
    {
        isGenerating = false;
        StopAllCoroutines();
    }
}