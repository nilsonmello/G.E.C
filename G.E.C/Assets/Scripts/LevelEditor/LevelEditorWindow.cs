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
    
    [MenuItem("Tools/Level Editor")]
    public static void ShowWindow()
    {
        GetWindow<LevelEditorWindow>("Level Editor");
    }

    private void OnEnable()
    {
        CreateNewMap();
    }

    private void OnGUI()
    {
        DrawToolbar();
        DrawTimeline();
        DrawInspector();
        
        if (isPlaying && currentSong)
        {
            currentTime += Time.deltaTime * playbackSpeed;
            if (currentTime >= currentSong.length)
            {
                currentTime = 0f;
                isPlaying = false;
            }
            Repaint();
        }
    }

    private void DrawToolbar()
    {
        GUILayout.BeginHorizontal(EditorStyles.toolbar);
        
        if (GUILayout.Button(isPlaying ? "❚❚" : "▶", EditorStyles.toolbarButton, GUILayout.Width(30)))
        {
            TogglePlayback();
        }
        
        float songLength = currentSong ? currentSong.length : 60f;
        float newTime = GUILayout.HorizontalSlider(currentTime, 0f, songLength, GUILayout.ExpandWidth(true));
        if (Mathf.Abs(newTime - currentTime) > 0.01f)
        {
            currentTime = newTime;
            Repaint();
        }
        
        GUILayout.Label($"{currentTime:F2}s / {songLength:F2}s", GUILayout.Width(100));
        
        GUILayout.Label("Zoom:", GUILayout.Width(40));
        timelineZoom = GUILayout.HorizontalSlider(timelineZoom, 0.1f, 3f, GUILayout.Width(100));
        
        if (GUILayout.Button("New", EditorStyles.toolbarButton))
        {
            CreateNewMap();
        }
        
        if (GUILayout.Button("Load", EditorStyles.toolbarButton))
        {
            LoadMap();
        }
        
        if (GUILayout.Button("Save", EditorStyles.toolbarButton))
        {
            SaveMap();
        }
        
        GUILayout.EndHorizontal();
        
        GUILayout.BeginHorizontal();
        mapName = EditorGUILayout.TextField("Map Name", mapName);
        currentSong = (AudioClip)EditorGUILayout.ObjectField("Song", currentSong, typeof(AudioClip), false);
        if (currentMap != null)
        {
            currentMap.bpm = EditorGUILayout.FloatField("BPM", currentMap.bpm);
            currentMap.offset = EditorGUILayout.FloatField("Offset", currentMap.offset);
        }
        GUILayout.EndHorizontal();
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
        
        float totalTime = currentSong ? currentSong.length : 60f;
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
        
        EditorGUILayout.EndScrollView();
    }

    private void DrawTimeSection(float time)
    {
        GUILayout.BeginHorizontal(GUILayout.Height(30));
        
        GUILayout.Label($"{time:F1}s", GUILayout.Width(100));
        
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
            
            GUI.Label(dropZone, existingNote.type == "Hold" ? "====" : "○", labelStyle);
            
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
            else if (evt.type == EventType.MouseDown && evt.button == 1) // Botão direito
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

    private Color GetNoteColor(string type)
    {
        return type == "Tap" ? tapColor : holdColor;
    }

    private void ShowNoteContextMenu(float time, int lane, NoteData existingNote)
    {
        GenericMenu menu = new GenericMenu();
        
        if (existingNote != null)
        {
            menu.AddItem(new GUIContent("Edit Note"), false, () => {
                selectedNote = existingNote;
                selectedEvent = null;
            });
            menu.AddItem(new GUIContent("Delete Note"), false, () => {
                currentMap.notes.Remove(existingNote);
                selectedNote = null;
            });
            menu.AddSeparator("");
        }
        
        menu.AddItem(new GUIContent("Add Tap Note"), false, () => CreateNote(time, lane, "Tap"));
        menu.AddItem(new GUIContent("Add Hold Note"), false, () => CreateNote(time, lane, "Hold"));
        
        menu.ShowAsContext();
    }

    private void ShowEventContextMenu(float time, EventData existingEvent)
    {
        GenericMenu menu = new GenericMenu();
        
        if (existingEvent != null)
        {
            menu.AddItem(new GUIContent("Edit Event"), false, () => {
                selectedEvent = existingEvent;
                selectedNote = null;
            });
            menu.AddItem(new GUIContent("Delete Event"), false, () => {
                currentMap.events.Remove(existingEvent);
                selectedEvent = null;
            });
            menu.AddSeparator("");
        }
        
        menu.AddItem(new GUIContent("Add SpawnParabola Event"), false, () => CreateEvent(time, "SpawnParabola"));
        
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
            requiredHoldTime = type == "Hold" ? 1f : 0f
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
        EditorGUILayout.LabelField("Note Properties", EditorStyles.boldLabel);
        
        selectedNote.time = EditorGUILayout.FloatField("Time", selectedNote.time);
        selectedNote.lane = EditorGUILayout.IntSlider("Lane", selectedNote.lane, 0, 3);
        
        string[] types = { "Tap", "Hold" };
        int typeIndex = System.Array.IndexOf(types, selectedNote.type);
        typeIndex = EditorGUILayout.Popup("Type", typeIndex, types);
        selectedNote.type = types[typeIndex];
        
        selectedNote.width = EditorGUILayout.FloatField("Width", selectedNote.width);
        selectedNote.height = EditorGUILayout.FloatField("Height", selectedNote.height);
        selectedNote.speed = EditorGUILayout.FloatField("Speed", selectedNote.speed);
        
        if (selectedNote.type == "Hold")
        {
            selectedNote.requiredHoldTime = EditorGUILayout.FloatField("Hold Time", selectedNote.requiredHoldTime);
        }
        
        EditorGUILayout.LabelField("Judgment Zones", EditorStyles.boldLabel);
        selectedNote.judgmentPerfect = EditorGUILayout.FloatField("Perfect", selectedNote.judgmentPerfect);
        selectedNote.judgmentGood = EditorGUILayout.FloatField("Good", selectedNote.judgmentGood);
        selectedNote.judgmentMiss = EditorGUILayout.FloatField("Miss", selectedNote.judgmentMiss);
        
        if (GUILayout.Button("Delete Note"))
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
        
        currentMap.song = currentSong ? currentSong.name : "";
        currentMap.bpm = EditorGUILayout.FloatField("BPM", currentMap.bpm);
        currentMap.offset = EditorGUILayout.FloatField("Offset", currentMap.offset);
        
        if (currentMap.notes != null)
        {
            GUILayout.Label($"Notes: {currentMap.notes.Count}");
            int tapCount = currentMap.notes.Count(n => n.type == "Tap");
            int holdCount = currentMap.notes.Count(n => n.type == "Hold");
            GUILayout.Label($"Tap: {tapCount}, Hold: {holdCount}");
        }
        
        if (currentMap.events != null)
        {
            GUILayout.Label($"Events: {currentMap.events.Count}");
        }
        
        if (GUILayout.Button("Clear All Notes & Events"))
        {
            if (EditorUtility.DisplayDialog("Clear All", "Are you sure you want to clear all notes and events?", "Yes", "No"))
            {
                currentMap.notes.Clear();
                currentMap.events.Clear();
                selectedNote = null;
                selectedEvent = null;
            }
        }
    }

    private void CreateNewMap()
    {
        currentMap = new MapData
        {
            song = "",
            bpm = 120,
            offset = 0,
            notes = new List<NoteData>(),
            events = new List<EventData>()
        };
        mapName = "new_map";
        currentSong = null;
        selectedNote = null;
        selectedEvent = null;
        currentTime = 0f;
        isPlaying = false;
    }

    private void LoadMap()
    {
        string path = EditorUtility.OpenFilePanel("Load Map", Application.streamingAssetsPath, "json");
        if (!string.IsNullOrEmpty(path))
        {
            string json = File.ReadAllText(path);
            currentMap = JsonUtility.FromJson<MapData>(json);
            
            if (!string.IsNullOrEmpty(currentMap.song))
            {
                currentSong = Resources.Load<AudioClip>(currentMap.song);
            }
            
            mapName = Path.GetFileNameWithoutExtension(path);
            selectedNote = null;
            selectedEvent = null;
            currentTime = 0f;
            isPlaying = false;
            Repaint();
        }
    }

    private void SaveMap()
    {
        if (currentMap == null) return;
        
        currentMap.song = currentSong ? currentSong.name : "";
        
        string path = EditorUtility.SaveFilePanel("Save Map", Application.streamingAssetsPath, mapName, "json");
        if (!string.IsNullOrEmpty(path))
        {
            string json = JsonUtility.ToJson(currentMap, true);
            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
            Debug.Log($"Map saved: {path}");
        }
    }

    private void TogglePlayback()
    {
        isPlaying = !isPlaying;
        if (isPlaying && currentTime >= (currentSong ? currentSong.length : 60f))
        {
            currentTime = 0f;
        }
    }
}