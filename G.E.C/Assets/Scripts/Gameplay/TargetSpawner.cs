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

    [Header("Audio Preloading")]
    public bool preloadAudio = true;
    public float preloadBufferTime = 3f;

    [Header("End Game Verification")]
    public float maxTargetClearTime = 10f; 

    private MapData currentMap;
    private AudioSource audioSource;
    private bool musicStarted = false;
    private AudioClip preloadedClip;
    private bool audioPreloaded = false;
    
    private bool isPaused = false;
    private float pauseStartTime;
    private float totalPauseTime = 0f;
    private float musicTimeWhenPaused = 0f;
    
    private Coroutine musicEndCheckCoroutine; 
    
    private bool allNotesSpawned = false; 

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.loop = false; 

        currentMap = MapLoader.LoadMap(mapFileName);

        if (currentMap == null)
        {
            return;
        }

        if (preloadAudio)
        {
            PreloadAudio();
        }

        StartCoroutine(SpawnMap());
    }

    void Update()
    {
        if (Time.timeScale == 0f && !isPaused && musicStarted)
        {
            PauseMusic();
        }
        else if (Time.timeScale == 1f && isPaused && musicStarted)
        {
            ResumeMusic();
        }
    }

    void PreloadAudio()
    {
        if (audioPreloaded) return;

        if (!string.IsNullOrEmpty(currentMap.songPath) || !string.IsNullOrEmpty(currentMap.song))
        {
            AudioClip clip = null;
            
            if (!string.IsNullOrEmpty(currentMap.songPath))
            {
                clip = Resources.Load<AudioClip>(currentMap.songPath);
            }
            
            if (clip == null && !string.IsNullOrEmpty(currentMap.song))
            {
                clip = Resources.Load<AudioClip>(currentMap.song);
            }
            
            if (clip != null)
            {
                preloadedClip = clip;
                audioPreloaded = true;
                
                GameObject tempAudioObject = new GameObject("TempAudioPreloader");
                AudioSource tempSource = tempAudioObject.AddComponent<AudioSource>();
                tempSource.clip = preloadedClip;
                tempSource.volume = 0f;
                tempSource.Play();
                StartCoroutine(DestroyTempAudio(tempAudioObject, 0.1f));
                
                Resources.UnloadUnusedAssets();
            }

        }
    }

    IEnumerator DestroyTempAudio(GameObject tempObject, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (tempObject != null)
            Destroy(tempObject);
    }

    IEnumerator SpawnMap()
    {
        yield return new WaitForSeconds(currentMap.offset);

        float startTime = Time.time;
        float musicStartTime = startTime + currentMap.musicOffset;

        if (!audioPreloaded && preloadAudio && currentMap.musicOffset > preloadBufferTime)
        {
            yield return new WaitForSeconds(currentMap.musicOffset - preloadBufferTime);
            PreloadAudio();
            yield return new WaitForSeconds(preloadBufferTime);
        }
        else if (!audioPreloaded && preloadAudio)
        {
            PreloadAudio();
        }

        StartCoroutine(SpawnTargetsCoroutine(startTime));
        StartCoroutine(PlayMusicCoroutine(musicStartTime));
        StartCoroutine(SpawnEventsCoroutine(startTime));
    }

    IEnumerator SpawnTargetsCoroutine(float startTime)
    {
        int noteIndex = 0;

        while (noteIndex < currentMap.notes.Count)
        {
            float elapsed = (Time.time - startTime) - totalPauseTime;
            NoteData note = currentMap.notes[noteIndex];
            
            if (elapsed >= note.time)
            {
                SpawnTarget(note);
                noteIndex++;
            }

            yield return null;
        }
        
        allNotesSpawned = true;
    }

    IEnumerator PlayMusicCoroutine(float musicStartTime)
    {
        float waitTime = musicStartTime - Time.time;
        
        if (waitTime > 0)
        {
            yield return new WaitForSeconds(waitTime);
        }

        if (audioSource != null)
        {
            AudioClip clipToPlay = null;
            
            if (audioPreloaded && preloadedClip != null)
            {
                clipToPlay = preloadedClip;
            }
            else
            {
                if (!string.IsNullOrEmpty(currentMap.songPath))
                {
                    clipToPlay = Resources.Load<AudioClip>(currentMap.songPath);
                }
                
                if (clipToPlay == null && !string.IsNullOrEmpty(currentMap.song))
                {
                    clipToPlay = Resources.Load<AudioClip>(currentMap.song);
                }
            }
            
            if (clipToPlay != null)
            {
                audioSource.clip = clipToPlay;
                audioSource.Play();
                musicStarted = true;
                
                if (musicEndCheckCoroutine != null) StopCoroutine(musicEndCheckCoroutine);
                musicEndCheckCoroutine = StartCoroutine(EndGameCheckCoroutine(clipToPlay.length));
            }
        }
    }
    
    IEnumerator EndGameCheckCoroutine(float clipLength)
    {
        float expectedMusicEndTime = (currentMap.musicOffset + clipLength) + Time.time;
        
        while (audioSource.isPlaying || (Time.time - totalPauseTime) < expectedMusicEndTime)
        {
            yield return null; 
        }

        yield return new WaitUntil(() => allNotesSpawned);

        InputManager inputManager = FindAnyObjectByType<InputManager>();
        
        if (inputManager == null)
        {
            EndGameSequence();
            yield break;
        }

        float startTime = Time.time;
        
        while (inputManager.ActiveTargetCount > 0 && (Time.time - startTime) < maxTargetClearTime)
        {
            yield return null;
        }
        
        EndGameSequence();
    }
    
    private void EndGameSequence()
    {
        if (MenuManager.Instance != null)
        {
            if (PauseBackgroundController.Instance != null)
            {
                PauseBackgroundController.Instance.ShowBackground();
            }
            MenuManager.Instance.ShowEndGameScreen();
        }

        Destroy(gameObject);
    }

    IEnumerator SpawnEventsCoroutine(float startTime)
    {
        if (currentMap.events == null) yield break;

        int eventIndex = 0;

        while (eventIndex < currentMap.events.Count)
        {
            float elapsed = (Time.time - startTime) - totalPauseTime;
            EventData evt = currentMap.events[eventIndex];
            
            if (elapsed >= evt.time)
            {
                HandleEvent(evt);
                eventIndex++;
            }

            yield return null;
        }
    }

    public void PauseMusic()
    {
        if (audioSource != null && audioSource.isPlaying && musicStarted)
        {
            musicTimeWhenPaused = audioSource.time;
            audioSource.Pause();
            pauseStartTime = Time.realtimeSinceStartup;
            isPaused = true;
        }
    }

    public void ResumeMusic()
    {
        if (audioSource != null && !audioSource.isPlaying && musicStarted && isPaused)
        {
            float pauseDuration = Time.realtimeSinceStartup - pauseStartTime;
            totalPauseTime += pauseDuration;
            
            audioSource.time = musicTimeWhenPaused;
            audioSource.Play();
            isPaused = false;
        }
    }

    public void OnGamePaused()
    {
        PauseMusic();
    }

    public void OnGameResumed()
    {
        ResumeMusic();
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
            VerticalPhysicsSpawner spawner = FindAnyObjectByType<VerticalPhysicsSpawner>();
            if (spawner != null)
            {
                spawner.SpawnObject();
            }
        }
    }

    KeyCode GetKeyFromLane(int lane)
    {
        KeyCode[] keys = { KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R };
        return keys[Mathf.Clamp(lane, 0, keys.Length - 1)];
    }

    void Awake()
    {
        if (targetPrefabs != null && targetPrefabs.Length > 0)
        {
            foreach (var prefab in targetPrefabs)
            {
                if (prefab != null)
                {
                    var temp = Instantiate(prefab);
                    temp.SetActive(false);
                    Destroy(temp);
                }
            }
        }
    }

    void OnDestroy()
    {
        if (preloadedClip != null)
        {
            Resources.UnloadAsset(preloadedClip);
        }
    }
}