using UnityEngine;
using System.Collections;

public class SongController : MonoBehaviour
{
    [Header("Configuração da Música")]
    public AudioClip song;
    public float bpm = 120f;
    public float songStartDelay = 2f;
    public float noteLeadTime = 2f;
    public float audioOffset = 0f;

    [Header("Referências")]
    public NoteGenerator noteGenerator;
    public RhythmManager rhythmManager;

    [Header("Controles")]
    public KeyCode startKey = KeyCode.Space;
    public KeyCode clearKey = KeyCode.C;
    public KeyCode stopKey = KeyCode.X;

    [Header("Geração para Música")]
    public bool generateForFullSong = true;
    public float initialCountdown = 2f;

    private AudioSource audioSource;
    private float songStartTime;
    private bool songPlaying = false;
    private bool generationStarted = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        DisplayControls();
        DisplayConfiguredKeys();
    }

    void Update()
    {
        if (!songPlaying && Input.GetKeyDown(startKey) && song != null)
        {
            StartSongWithMusic();
        }
        
        if (!generationStarted && Input.GetKeyDown(KeyCode.P))
        {
            StartPatternOnly();
        }
        
        if (Input.GetKeyDown(clearKey))
        {
            ClearAll();
        }
        
        if (Input.GetKeyDown(stopKey))
        {
            StopAll();
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha1)) SpawnSingleNote(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SpawnSingleNote(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SpawnSingleNote(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SpawnSingleNote(3);
    }

    public void StartSongWithMusic()
    {
        if (songPlaying) return;

        songPlaying = true;
        generationStarted = true;
        
        if (rhythmManager != null)
        {
            rhythmManager.bpm = bpm;
            rhythmManager.StartGame();
        }

        if (noteGenerator != null)
        {
            noteGenerator.bpm = bpm;
            noteGenerator.noteLeadTime = noteLeadTime;
            
            if (generateForFullSong && song != null)
            {
                CreateSongMap();
            }
            else if (noteGenerator.songMap.Count == 0)
            {
                noteGenerator.CreateAlternatingPattern(32);
            }
            
            noteGenerator.ClearAllNotes();
        }

        Invoke("PlayAudio", songStartDelay);
    }

    void CreateSongMap()
    {
        if (noteGenerator == null || song == null) return;

        noteGenerator.songMap.Clear();
        
        float songDuration = song.length;
        float beatInterval = 60f / bpm;
        
        int totalBeats = Mathf.FloorToInt((songDuration - initialCountdown) / beatInterval);
        
        for (int i = 0; i < totalBeats; i++)
        {
            float noteTime = initialCountdown + (i * beatInterval);
            int laneIndex = i % 4;
            
            noteGenerator.songMap.Add(new NoteData { 
                time = noteTime, 
                laneIndex = laneIndex 
            });
        }
    }

    public void StartPatternOnly()
    {
        if (generationStarted) return;

        generationStarted = true;
        
        if (noteGenerator != null)
        {
            if (noteGenerator.songMap.Count == 0)
            {
                noteGenerator.CreateAlternatingPattern(32);
            }
            
            noteGenerator.ClearAllNotes();
            noteGenerator.StartGeneration();
        }

        if (rhythmManager != null)
        {
            rhythmManager.StartGame();
        }
    }

    void PlayAudio()
    {
        if (song != null)
        {
            audioSource.clip = song;
            audioSource.Play();
            songStartTime = Time.time;
            
            if (noteGenerator != null)
            {
                float syncOffset = 0.1f;
                noteGenerator.StartGeneration(songStartTime + syncOffset);
            }

            Debug.Log($"music started, dur: {song.length:F1}s");
            
            Invoke("OnSongEnd", song.length + 1f);
        }
    }

    void OnSongEnd()
    {
        if (noteGenerator != null)
        {
            noteGenerator.StopGeneration();
        }
        songPlaying = false;
    }

    void SpawnSingleNote(int laneIndex)
    {
        if (noteGenerator != null && noteGenerator.notePrefab != null && 
            noteGenerator.spawnPoints.Length > laneIndex && noteGenerator.hitAreas.Length > laneIndex)
        {
            if (!IsNoteInLane(laneIndex))
            {
                GameObject note = Instantiate(noteGenerator.notePrefab, 
                    noteGenerator.spawnPoints[laneIndex].position, Quaternion.identity);
                RhythmTarget target = note.GetComponent<RhythmTarget>();
                
                if (target != null)
                {
                    target.targetTime = Time.time + 2f;
                    target.hitArea = noteGenerator.hitAreas[laneIndex];
                    
                    string laneKey = GetLaneKeyName(laneIndex);
                    Debug.Log($"individual note: Lane {laneIndex} ({laneKey})");
                }
            }
        }
    }

    bool IsNoteInLane(int laneIndex)
    {
        if (noteGenerator == null) return false;
        
        RhythmTarget[] targets = FindObjectsByType<RhythmTarget>(FindObjectsSortMode.None);
        Vector3 laneSpawnPos = noteGenerator.spawnPoints[laneIndex].position;
        
        foreach (RhythmTarget target in targets)
        {
            if (target != null && Vector3.Distance(target.transform.position, laneSpawnPos) < 0.5f)
            {
                return true;
            }
        }
        return false;
    }

    void ClearAll()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        
        if (noteGenerator != null)
        {
            noteGenerator.ClearAllNotes();
            noteGenerator.StopGeneration();
        }
        
        songPlaying = false;
        generationStarted = false;
        
        if (rhythmManager != null)
        {
            rhythmManager.combo = 0;
            rhythmManager.score = 0;
            rhythmManager.UpdateUI();
        }

    }

    void StopAll()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        
        if (noteGenerator != null)
        {
            noteGenerator.StopGeneration();
        }
        
        generationStarted = false;
    }

    string GetLaneKeyName(int laneIndex)
    {
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        System.Array.Sort(buttons, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
        
        if (laneIndex < buttons.Length && buttons[laneIndex] != null)
        {
            return buttons[laneIndex].activationKey.ToString();
        }
        
        return "Unknown";
    }

    void DisplayControls()
    {

    }

    void DisplayConfiguredKeys()
    {
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        System.Array.Sort(buttons, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    }

    public float GetSongTime()
    {
        if (songPlaying && audioSource.isPlaying)
        {
            return audioSource.time;
        }
        return 0f;
    }

    public bool IsSongPlaying()
    {
        return songPlaying && audioSource.isPlaying;
    }
}