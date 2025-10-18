using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class LevelEditorWindow : EditorWindow
{
    private MapData currentMap;
    private string mapName = "new_map";
    private AudioClip currentSong;
    private float currentTime = 0f;
    private bool isPlaying = false;
    private float playbackSpeed = 1f;
    private Vector2 scrollPosition;
    private float timelineZoom = 1f;
    
    private float laneWidth = 80f;
    private float timelineHeight = 600f;
    private float timePerPixel = 2f;
    
    private NoteData selectedNote;
    private EventData selectedEvent;
    
    private Color tapColor = new Color(0.2f, 0.6f, 1f, 1f);
    private Color holdColor = new Color(1f, 0.5f, 0.2f, 1f);
    private Color eventColor = new Color(0.2f, 1f, 0.6f, 1f);
    
    private AudioSource previewAudioSource;
    
    [MenuItem("Tools/Level Editor")]
    public static void ShowWindow()
    {
        GetWindow<LevelEditorWindow>("Level Editor");
    }

    private void OnEnable()
    {
        GameObject audioGameObject = new GameObject("LevelEditorAudio");
        audioGameObject.hideFlags = HideFlags.HideAndDontSave;
        previewAudioSource = audioGameObject.AddComponent<AudioSource>();
        
        CreateNewMap();
    }

    private void OnDisable()
    {
        if (previewAudioSource != null)
        {
            if (previewAudioSource.gameObject != null)
                DestroyImmediate(previewAudioSource.gameObject);
        }
    }

    private void OnGUI()
    {
        DrawToolbar();
        DrawTimeline();
        DrawInspector();
        
        if (isPlaying && currentSong)
        {
            currentTime += Time.deltaTime * playbackSpeed;
            
            if (currentTime >= GetTotalMapTime())
            {
                StopPlayback();
            }
            Repaint();
        }
    }

    private float GetTotalMapTime()
    {
        float musicTime = currentSong ? currentSong.length : 60f;
        float lastNoteTime = 0f;
        
        if (currentMap?.notes != null && currentMap.notes.Count > 0)
        {
            lastNoteTime = currentMap.notes.Max(n => n.time);
        }
        
        return Mathf.Max(musicTime, lastNoteTime) + 2f;
    }

    private void DrawToolbar()
    {
        GUILayout.BeginHorizontal(EditorStyles.toolbar);
        
        if (GUILayout.Button(isPlaying ? "paused" : "playing", EditorStyles.toolbarButton, GUILayout.Width(30)))
        {
            TogglePlayback();
        }
        
        float totalTime = GetTotalMapTime();
        float newTime = GUILayout.HorizontalSlider(currentTime, 0f, totalTime, GUILayout.ExpandWidth(true));
        if (Mathf.Abs(newTime - currentTime) > 0.01f)
        {
            SeekToTime(newTime);
        }
        
        GUILayout.Label($"{currentTime:F2}s / {totalTime:F2}s", GUILayout.Width(100));
        
        GUILayout.Label("zoom:", GUILayout.Width(40));
        timelineZoom = GUILayout.HorizontalSlider(timelineZoom, 0.1f, 3f, GUILayout.Width(100));
        
        if (GUILayout.Button("new", EditorStyles.toolbarButton))
        {
            CreateNewMap();
        }
        
        if (GUILayout.Button("load", EditorStyles.toolbarButton))
        {
            LoadMap();
        }
        
        if (GUILayout.Button("save", EditorStyles.toolbarButton))
        {
            SaveMap();
        }
        
        GUILayout.EndHorizontal();
        
        GUILayout.BeginHorizontal();
        mapName = EditorGUILayout.TextField("map name", mapName);
        currentSong = (AudioClip)EditorGUILayout.ObjectField("song", currentSong, typeof(AudioClip), false);
        if (currentMap != null)
        {
            currentMap.bpm = EditorGUILayout.FloatField("BPM", currentMap.bpm);
            currentMap.offset = EditorGUILayout.FloatField("map Offset", currentMap.offset);
            currentMap.musicOffset = EditorGUILayout.FloatField("music offset", currentMap.musicOffset);
        }
        GUILayout.EndHorizontal();
        
        if (currentMap != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("music offset:");
            if (GUILayout.Button("-0.1s", GUILayout.Width(60)))
            {
                currentMap.musicOffset -= 0.1f;
                SeekToTime(currentTime);
            }
            if (GUILayout.Button("+0.1s", GUILayout.Width(60)))
            {
                currentMap.musicOffset += 0.1f;
                SeekToTime(currentTime);
            }
            if (GUILayout.Button("-0.01s", GUILayout.Width(60)))
            {
                currentMap.musicOffset -= 0.01f;
                SeekToTime(currentTime);
            }
            if (GUILayout.Button("+0.01s", GUILayout.Width(60)))
            {
                currentMap.musicOffset += 0.01f;
                SeekToTime(currentTime);
            }
            if (GUILayout.Button("reset", GUILayout.Width(60)))
            {
                currentMap.musicOffset = 0f;
                SeekToTime(currentTime);
            }
            GUILayout.EndHorizontal();
            
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Timing Info:", EditorStyles.boldLabel);
            GUILayout.EndHorizontal();
            
            GUILayout.BeginHorizontal();
            GUILayout.Label($"• targets start in: {currentMap.offset:F2}s");
            GUILayout.EndHorizontal();
            
            GUILayout.BeginHorizontal();
            GUILayout.Label($"• music starts in: {currentMap.offset + currentMap.musicOffset:F2}s");
            GUILayout.EndHorizontal();
            
            if (currentMap.notes != null && currentMap.notes.Count > 0)
            {
                float firstNoteTime = currentMap.notes.Min(n => n.time);
                GUILayout.BeginHorizontal();
                GUILayout.Label($"• first target: {firstNoteTime:F2}s");
                GUILayout.EndHorizontal();
            }
        }
    }

    private void SeekToTime(float time)
    {
        currentTime = time;
        
        if (previewAudioSource != null && currentSong != null && previewAudioSource.clip == currentSong)
        {
            float audioTime = Mathf.Max(0f, currentTime - currentMap.musicOffset);
            if (audioTime < currentSong.length)
            {
                previewAudioSource.time = audioTime;
                if (isPlaying && !previewAudioSource.isPlaying)
                {
                    previewAudioSource.Play();
                }
                else if (!isPlaying && previewAudioSource.isPlaying)
                {
                    previewAudioSource.Pause();
                }
            }
            else
            {
                previewAudioSource.Stop();
            }
        }
    }

    private void DrawTimeline()
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label("Time", GUILayout.Width(100));
        GUILayout.Label("Q", GUILayout.Width(laneWidth));
        GUILayout.Label("W", GUILayout.Width(laneWidth));
        GUILayout.Label("E", GUILayout.Width(laneWidth));
        GUILayout.Label("R", GUILayout.Width(laneWidth));
        GUILayout.Label("Events", GUILayout.Width(100));
        GUILayout.EndHorizontal();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(timelineHeight));
        
        float totalTime = GetTotalMapTime();
        float timeStep = Mathf.Max(0.5f, 1f / timelineZoom);
        
        for (float t = 0; t < totalTime; t += timeStep)
        {
            DrawTimeSection(t);
        }
        
        if (currentMap != null && currentMap.notes != null)
        {
            foreach (NoteData note in currentMap.notes)
            {
                DrawNoteOnTimeline(note);
            }
        }
        
        if (currentMap != null && currentMap.events != null)
        {
            foreach (EventData evt in currentMap.events)
            {
                DrawEventOnTimeline(evt);
            }
        }
        
        DrawCurrentTimeLine();
        
        DrawMusicOffsetLine();
        
        DrawMapStartLine();
        
        EditorGUILayout.EndScrollView();
    }

    private void DrawTimeSection(float time)
    {
        GUILayout.BeginHorizontal(GUILayout.Height(30));
        
        GUIStyle timeStyle = new GUIStyle(GUI.skin.label);
        if (Mathf.Abs(time - (currentMap.offset + currentMap.musicOffset)) < 0.01f)
        {
            timeStyle.normal.textColor = Color.yellow;
            timeStyle.fontStyle = FontStyle.Bold;
        }
        else if (Mathf.Abs(time - currentMap.offset) < 0.01f)
        {
            timeStyle.normal.textColor = Color.green;
            timeStyle.fontStyle = FontStyle.Bold;
        }
        GUILayout.Label($"{time:F1}s", timeStyle, GUILayout.Width(100));
        
        for (int lane = 0; lane < 4; lane++)
        {
            DrawLaneDropZone(time, lane);
        }
        
        DrawEventDropZone(time);
        
        GUILayout.EndHorizontal();
    }

    private void DrawLaneDropZone(float time, int lane)
    {
        Rect dropZone = GUILayoutUtility.GetRect(laneWidth, 30, GUILayout.Width(laneWidth));
        
        NoteData existingNote = currentMap?.notes?.Find(n => 
            Mathf.Abs(n.time - time) < 0.1f && n.lane == lane);
        
        if (existingNote != null)
        {
            Color noteColor = GetNoteColor(existingNote.type);
            EditorGUI.DrawRect(dropZone, noteColor);
            
            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.alignment = TextAnchor.MiddleCenter;
            labelStyle.normal.textColor = Color.white;
            
            GUI.Label(dropZone, existingNote.type == "Hold" ? "=" : "○", labelStyle);
            
            if (selectedNote == existingNote)
            {
                EditorGUI.DrawRect(new Rect(dropZone.x, dropZone.y, dropZone.width, 3f), Color.yellow);
            }
        }
        else
        {
            EditorGUI.DrawRect(dropZone, new Color(0.3f, 0.3f, 0.3f, 0.3f));
        }
        
        Event evt = Event.current;
        if (dropZone.Contains(evt.mousePosition))
        {
            if (evt.type == EventType.MouseDown && evt.button == 0)
            {
                if (existingNote != null)
                {
                    selectedNote = existingNote;
                    selectedEvent = null;
                }
                else
                {
                    ShowNoteContextMenu(time, lane, existingNote);
                }
                evt.Use();
            }
            else if (evt.type == EventType.MouseDown && evt.button == 1)
            {
                ShowNoteContextMenu(time, lane, existingNote);
                evt.Use();
            }
        }
        
        EditorGUI.DrawRect(new Rect(dropZone.x, dropZone.y, dropZone.width, 1f), Color.gray);
        EditorGUI.DrawRect(new Rect(dropZone.x, dropZone.yMax - 1f, dropZone.width, 1f), Color.gray);
    }

    private void DrawEventDropZone(float time)
    {
        Rect dropZone = GUILayoutUtility.GetRect(100, 30, GUILayout.Width(100));
        
        EventData existingEvent = currentMap?.events?.Find(e => Mathf.Abs(e.time - time) < 0.1f);
        
        if (existingEvent != null)
        {
            EditorGUI.DrawRect(dropZone, eventColor);
            
            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.alignment = TextAnchor.MiddleCenter;
            labelStyle.normal.textColor = Color.white;
            
            GUI.Label(dropZone, "Event", labelStyle);
            
            if (selectedEvent == existingEvent)
            {
                EditorGUI.DrawRect(new Rect(dropZone.x, dropZone.y, dropZone.width, 3f), Color.yellow);
            }
        }
        else
        {
            EditorGUI.DrawRect(dropZone, new Color(0.3f, 0.3f, 0.3f, 0.3f));
        }
        
        Event evt = Event.current;
        if (dropZone.Contains(evt.mousePosition))
        {
            if (evt.type == EventType.MouseDown && evt.button == 0)
            {
                if (existingEvent != null)
                {
                    selectedEvent = existingEvent;
                    selectedNote = null;
                }
                else
                {
                    ShowEventContextMenu(time, existingEvent);
                }
                evt.Use();
            }
            else if (evt.type == EventType.MouseDown && evt.button == 1)
            {
                ShowEventContextMenu(time, existingEvent);
                evt.Use();
            }
        }
        
        EditorGUI.DrawRect(new Rect(dropZone.x, dropZone.y, dropZone.width, 1f), Color.gray);
        EditorGUI.DrawRect(new Rect(dropZone.x, dropZone.yMax - 1f, dropZone.width, 1f), Color.gray);
    }

    private void DrawNoteOnTimeline(NoteData note)
    {
    }

    private void DrawEventOnTimeline(EventData evt)
    {
    }

    private void DrawCurrentTimeLine()
    {
        Rect timelineRect = GUILayoutUtility.GetLastRect();
        float yPos = ((currentTime * timePerPixel * timelineZoom) % timelineHeight) + 60f;
        
        if (yPos < timelineHeight + 60f)
        {
            EditorGUI.DrawRect(new Rect(0, yPos, position.width, 2f), Color.red);
        }
    }

    private void DrawMusicOffsetLine()
    {
        Rect timelineRect = GUILayoutUtility.GetLastRect();
        float musicStartTime = currentMap.offset + currentMap.musicOffset;
        float yPos = ((musicStartTime * timePerPixel * timelineZoom) % timelineHeight) + 60f;
        
        if (yPos < timelineHeight + 60f)
        {
            EditorGUI.DrawRect(new Rect(0, yPos, position.width, 2f), Color.yellow);
            
            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.normal.textColor = Color.yellow;
            labelStyle.fontStyle = FontStyle.Bold;
            GUI.Label(new Rect(5, yPos - 15f, 200, 20), $"music start: {musicStartTime:F2}s", labelStyle);
        }
    }

    private void DrawMapStartLine()
    {
        Rect timelineRect = GUILayoutUtility.GetLastRect();
        float yPos = ((currentMap.offset * timePerPixel * timelineZoom) % timelineHeight) + 60f;
        
        if (yPos < timelineHeight + 60f)
        {
            EditorGUI.DrawRect(new Rect(0, yPos, position.width, 2f), Color.green);
            
            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.normal.textColor = Color.green;
            labelStyle.fontStyle = FontStyle.Bold;
            GUI.Label(new Rect(5, yPos + 5f, 200, 20), $"map start: {currentMap.offset:F2}s", labelStyle);
        }
    }

    private Color GetNoteColor(string type)
    {
        return type == "tap" ? tapColor : holdColor;
    }

    private void ShowNoteContextMenu(float time, int lane, NoteData existingNote)
    {
        GenericMenu menu = new GenericMenu();
        
        if (existingNote != null)
        {
            menu.AddItem(new GUIContent("edit note"), false, () => {
                selectedNote = existingNote;
                selectedEvent = null;
            });
            menu.AddItem(new GUIContent("delete note"), false, () => {
                currentMap.notes.Remove(existingNote);
                selectedNote = null;
            });
            menu.AddSeparator("");
        }
        
        menu.AddItem(new GUIContent("add tap note"), false, () => CreateNote(time, lane, "tap"));
        menu.AddItem(new GUIContent("add hold note"), false, () => CreateNote(time, lane, "hold"));
        
        menu.ShowAsContext();
    }

    private void ShowEventContextMenu(float time, EventData existingEvent)
    {
        GenericMenu menu = new GenericMenu();
        
        if (existingEvent != null)
        {
            menu.AddItem(new GUIContent("edit event"), false, () => {
                selectedEvent = existingEvent;
                selectedNote = null;
            });
            menu.AddItem(new GUIContent("delete event"), false, () => {
                currentMap.events.Remove(existingEvent);
                selectedEvent = null;
            });
            menu.AddSeparator("");
        }
        
        menu.AddItem(new GUIContent("add SpawnParabola event"), false, () => CreateEvent(time, "SpawnParabola"));
        
        menu.ShowAsContext();
    }

    private void CreateNote(float time, int lane, string type)
    {
        if (currentMap.notes == null) currentMap.notes = new List<NoteData>();
        
        NoteData newNote = new NoteData
        {
            time = time,
            lane = lane,
            type = type,
            width = 100f,
            height = 100f,
            speed = 200f,
            judgmentPerfect = 20f,
            judgmentGood = 50f,
            judgmentMiss = 400f,
            requiredHoldTime = type == "hold" ? 1f : 0f
        };
        
        currentMap.notes.Add(newNote);
        selectedNote = newNote;
        selectedEvent = null;
        
        currentMap.notes = currentMap.notes.OrderBy(n => n.time).ToList();
    }

    private void CreateEvent(float time, string type)
    {
        if (currentMap.events == null) currentMap.events = new List<EventData>();
        
        EventData newEvent = new EventData
        {
            time = time,
            type = type,
            height = 5f,
            duration = 1f
        };
        
        currentMap.events.Add(newEvent);
        selectedEvent = newEvent;
        selectedNote = null;
        
        currentMap.events = currentMap.events.OrderBy(e => e.time).ToList();
    }

    private void DrawInspector()
    {
        GUILayout.BeginVertical(GUILayout.Width(300));
        
        if (selectedNote != null)
        {
            DrawNoteInspector();
        }
        else if (selectedEvent != null)
        {
            DrawEventInspector();
        }
        else
        {
            DrawMapProperties();
        }
        
        GUILayout.EndVertical();
    }

    private void DrawNoteInspector()
    {
        EditorGUILayout.LabelField("note properties", EditorStyles.boldLabel);
        
        selectedNote.time = EditorGUILayout.FloatField("time", selectedNote.time);
        selectedNote.lane = EditorGUILayout.IntSlider("lane", selectedNote.lane, 0, 3);
        
        string[] types = { "tap", "hold" };
        int typeIndex = System.Array.IndexOf(types, selectedNote.type);
        typeIndex = EditorGUILayout.Popup("type", typeIndex, types);
        selectedNote.type = types[typeIndex];
        
        selectedNote.width = EditorGUILayout.FloatField("width", selectedNote.width);
        selectedNote.height = EditorGUILayout.FloatField("height", selectedNote.height);
        selectedNote.speed = EditorGUILayout.FloatField("speed", selectedNote.speed);
        
        if (selectedNote.type == "hold")
        {
            selectedNote.requiredHoldTime = EditorGUILayout.FloatField("hold time", selectedNote.requiredHoldTime);
        }
        
        EditorGUILayout.LabelField("judgment zones", EditorStyles.boldLabel);
        selectedNote.judgmentPerfect = EditorGUILayout.FloatField("Perfect", selectedNote.judgmentPerfect);
        selectedNote.judgmentGood = EditorGUILayout.FloatField("good", selectedNote.judgmentGood);
        selectedNote.judgmentMiss = EditorGUILayout.FloatField("miss", selectedNote.judgmentMiss);
        
        if (GUILayout.Button("delete note"))
        {
            currentMap.notes.Remove(selectedNote);
            selectedNote = null;
        }
    }

    private void DrawEventInspector()
    {
        EditorGUILayout.LabelField("Event Properties", EditorStyles.boldLabel);
        
        selectedEvent.time = EditorGUILayout.FloatField("Time", selectedEvent.time);
        selectedEvent.type = EditorGUILayout.TextField("Type", selectedEvent.type);
        
        if (selectedEvent.type == "SpawnParabola")
        {
            selectedEvent.height = EditorGUILayout.FloatField("Height", selectedEvent.height);
            selectedEvent.duration = EditorGUILayout.FloatField("Duration", selectedEvent.duration);
        }
        
        if (GUILayout.Button("Delete Event"))
        {
            currentMap.events.Remove(selectedEvent);
            selectedEvent = null;
        }
    }

    private void DrawMapProperties()
    {
        EditorGUILayout.LabelField("Map Properties", EditorStyles.boldLabel);
        
        if (currentMap == null)
        {
            GUILayout.Label("No map loaded.");
            return;
        }
        
        if (currentSong != null)
        {
            currentMap.song = currentSong.name;
            currentMap.songPath = GetSongPath(currentSong);
        }
        else
        {
            currentMap.song = "";
            currentMap.songPath = "";
        }
        
        currentMap.bpm = EditorGUILayout.FloatField("BPM", currentMap.bpm);
        currentMap.offset = EditorGUILayout.FloatField("map offset", currentMap.offset);
        currentMap.musicOffset = EditorGUILayout.FloatField("music offset", currentMap.musicOffset);
        
        EditorGUILayout.HelpBox(
            "Map Offset: general delau)\n" +
            "Music Offset: music delay\n\n" +
            "target starts in offset:\n", 
            MessageType.Info
        );
        
        if (currentMap.notes != null)
        {
            GUILayout.Label($"notes: {currentMap.notes.Count}");
            int tapCount = currentMap.notes.Count(n => n.type == "tap");
            int holdCount = currentMap.notes.Count(n => n.type == "hold");
            GUILayout.Label($"tap: {tapCount}, hold: {holdCount}");
            
            if (currentMap.notes.Count > 0)
            {
                float firstNote = currentMap.notes.Min(n => n.time);
                float lastNote = currentMap.notes.Max(n => n.time);
                GUILayout.Label($"first Note: {firstNote:F2}s");
                GUILayout.Label($"last Note: {lastNote:F2}s");
                GUILayout.Label($"duration: {lastNote - firstNote:F2}s");
            }
        }
        
        if (currentMap.events != null)
        {
            GUILayout.Label($"events: {currentMap.events.Count}");
        }
        
        if (GUILayout.Button("clear all Notes & events"))
        {
            if (EditorUtility.DisplayDialog("clear all", "are you sure you want to clear all notes and events?", "yyes", "no"))
            {
                currentMap.notes.Clear();
                currentMap.events.Clear();
                selectedNote = null;
                selectedEvent = null;
            }
        }
    }

    private string GetSongPath(AudioClip clip)
    {
        if (clip == null) return "";
        
        string assetPath = AssetDatabase.GetAssetPath(clip);
        assetPath = Path.ChangeExtension(assetPath, null);
        
        int resourcesIndex = assetPath.IndexOf("/Resources/");
        if (resourcesIndex >= 0)
        {
            string pathAfterResources = assetPath.Substring(resourcesIndex + "/Resources/".Length);
            return pathAfterResources;
        }
        else
        {
            return clip.name;
        }
    }

    private void CreateNewMap()
    {
        currentMap = new MapData
        {
            song = "",
            songPath = "",
            bpm = 120,
            offset = 0,
            musicOffset = 0,
            notes = new List<NoteData>(),
            events = new List<EventData>()
        };
        mapName = "new_map";
        currentSong = null;
        selectedNote = null;
        selectedEvent = null;
        currentTime = 0f;
        isPlaying = false;
        
        if (previewAudioSource != null)
        {
            previewAudioSource.Stop();
            previewAudioSource.clip = null;
        }
    }

    private void LoadMap()
    {
        string path = EditorUtility.OpenFilePanel("load map", Application.streamingAssetsPath, "json");
        if (!string.IsNullOrEmpty(path))
        {
            string json = File.ReadAllText(path);
            currentMap = JsonUtility.FromJson<MapData>(json);
            
            if (currentMap.musicOffset == 0 && currentMap.notes != null && currentMap.notes.Count > 0)
            {
                float firstNoteTime = currentMap.notes.Min(n => n.time);
                currentMap.musicOffset = Mathf.Max(0, firstNoteTime - 2f);
            }
            
            if (!string.IsNullOrEmpty(currentMap.songPath))
            {
                currentSong = Resources.Load<AudioClip>(currentMap.songPath);
                if (currentSong == null)
                {
                    currentSong = Resources.Load<AudioClip>(currentMap.song);
                }
            }
            else if (!string.IsNullOrEmpty(currentMap.song))
            {
                currentSong = Resources.Load<AudioClip>(currentMap.song);
            }
            
            mapName = Path.GetFileNameWithoutExtension(path);
            selectedNote = null;
            selectedEvent = null;
            currentTime = 0f;
            isPlaying = false;
            
            if (previewAudioSource != null)
            {
                previewAudioSource.Stop();
                previewAudioSource.clip = currentSong;
            }
            
            Repaint();
        }
    }

    private void SaveMap()
    {
        if (currentMap == null) return;
        
        if (currentSong != null)
        {
            currentMap.song = currentSong.name;
            currentMap.songPath = GetSongPath(currentSong);
        }
        else
        {
            currentMap.song = "";
            currentMap.songPath = "";
        }
        
        string path = EditorUtility.SaveFilePanel("Save Map", Application.streamingAssetsPath, mapName, "json");
        if (!string.IsNullOrEmpty(path))
        {
            string json = JsonUtility.ToJson(currentMap, true);
            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
        }
    }

    private void TogglePlayback()
    {
        if (isPlaying)
        {
            StopPlayback();
        }
        else
        {
            StartPlayback();
        }
    }

    private void StartPlayback()
    {
        if (currentSong != null && previewAudioSource != null)
        {
            previewAudioSource.clip = currentSong;
            float audioTime = Mathf.Max(0f, currentTime - currentMap.musicOffset);
            previewAudioSource.time = audioTime;
            previewAudioSource.Play();
        }
        isPlaying = true;
    }

    private void StopPlayback()
    {
        if (previewAudioSource != null)
        {
            previewAudioSource.Pause();
        }
        isPlaying = false;
    }
}