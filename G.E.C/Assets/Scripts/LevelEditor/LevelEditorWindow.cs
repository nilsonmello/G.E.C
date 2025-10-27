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
            if (isPlaying || Event.current.type == EventType.Used)
            {
                Repaint();
            }
        }
    }

    private float GetTotalMapTime()
    {
        float musicTime = currentSong ? currentSong.length : 60f;
        float lastNoteTime = 0f;
        
        if (currentMap?.notes != null && currentMap.notes.Count > 0)
        {
            lastNoteTime = currentMap.notes.Max(n => n.time + (n.type == "hold" ? n.requiredHoldTime : 0f));
        }
        
        return Mathf.Max(musicTime, lastNoteTime) + 2f;
    }

    private void DrawToolbar()
    {
        GUILayout.BeginHorizontal(EditorStyles.toolbar);
        
        if (GUILayout.Button(isPlaying ? "❚❚" : "▶", EditorStyles.toolbarButton, GUILayout.Width(30)))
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
        
        if (previewAudioSource != null && currentSong != null)
        {
            previewAudioSource.clip = currentSong;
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
        Repaint();
    }

    private void DrawTimeline()
    {
        if (currentMap == null) return;

        float totalTime = GetTotalMapTime();

        float beatDuration = 60f / Mathf.Max(currentMap.bpm, 1f);
        int subdivisions = Mathf.Clamp(Mathf.RoundToInt(timelineZoom * 4), 1, 16);
        float timeStep = beatDuration / subdivisions;

        float lineHeight = 30f;
        int totalSteps = Mathf.CeilToInt(totalTime / timeStep);
        float totalHeight = totalSteps * lineHeight + 50f;

        float eventLaneWidth = 100f;

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(timelineHeight));

        Rect scrollRect = GUILayoutUtility.GetRect(position.width - 20, totalHeight);

        float startYOffset = 25f;
        float timelineAreaY = scrollRect.y;

        if (Event.current.type == EventType.Repaint)
        {
            Rect headerRect = new Rect(scrollRect.x, scrollRect.y, scrollRect.width, 25);
            EditorGUI.DrawRect(headerRect, new Color(0.15f, 0.15f, 0.15f));

            GUI.Label(new Rect(scrollRect.x + 5, scrollRect.y + 5, 100, 20), "Time", EditorStyles.boldLabel);
            GUI.Label(new Rect(scrollRect.x + 105, scrollRect.y + 5, laneWidth * 4, 20), "Notes (Q,W,E,R)", EditorStyles.boldLabel);
            GUI.Label(new Rect(scrollRect.x + 105 + laneWidth * 4, scrollRect.y + 5, eventLaneWidth, 20), "Events", EditorStyles.boldLabel);

            EditorGUI.DrawRect(new Rect(scrollRect.x + 100, scrollRect.y, 1, 25), Color.black);
            EditorGUI.DrawRect(new Rect(scrollRect.x + 100 + laneWidth * 4, scrollRect.y, 1, 25), Color.black);
        }

        float visibleStartTime = (scrollPosition.y / lineHeight) * timeStep;
        float visibleEndTime = ((scrollPosition.y + timelineHeight) / lineHeight) * timeStep;

        int startLine = Mathf.Max(0, Mathf.FloorToInt(visibleStartTime / timeStep));
        int endLine = Mathf.Min(totalSteps, Mathf.CeilToInt(visibleEndTime / timeStep) + 1);

        for (int i = startLine; i < endLine; i++)
        {
            float time = i * timeStep;
            float y = timelineAreaY + i * lineHeight;

            DrawTimeSection(time, y, beatDuration, lineHeight, eventLaneWidth);
        }

        if (currentMap?.notes != null)
        {
            foreach (NoteData note in currentMap.notes)
            {
                if (note.time >= visibleStartTime && note.time <= visibleEndTime)
                {
                    DrawNoteOnTimeline(note, timelineAreaY, lineHeight, timeStep);
                }
            }
        }

        if (currentMap?.events != null)
        {
            foreach (EventData evt in currentMap.events)
            {
                if (evt.time >= visibleStartTime && evt.time <= visibleEndTime)
                {
                    DrawEventOnTimeline(evt, timelineAreaY, lineHeight, timeStep);
                }
            }
        }

        DrawCurrentTimeLine(timelineAreaY, lineHeight, timeStep);
        DrawMusicOffsetLine(timelineAreaY, lineHeight, timeStep);
        DrawMapStartLine(timelineAreaY, lineHeight, timeStep);

        EditorGUILayout.EndScrollView();
    }

    private void DrawTimeSection(float time, float y, float beatDuration, float lineHeight, float eventLaneWidth)
    {
        bool isFullBeat = Mathf.Abs((time % beatDuration)) < 0.001f;
        Color lineColor = isFullBeat ? new Color(1f, 1f, 1f, 0.3f) : new Color(1f, 1f, 1f, 0.08f);
        EditorGUI.DrawRect(new Rect(0, y, position.width, 1f), lineColor);

        Rect timeRect = new Rect(5, y + 5, 90, 20);
        GUIStyle timeStyle = new GUIStyle(EditorStyles.label);
        timeStyle.normal.textColor = isFullBeat ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        GUI.Label(timeRect, $"{time:F2}s", timeStyle);

        for (int lane = 0; lane < 4; lane++)
        {
            float x = 100 + lane * laneWidth;
            Rect laneRect = new Rect(x + 2, y + 2, laneWidth - 4, lineHeight - 4);

            EditorGUI.DrawRect(laneRect, new Color(0.25f, 0.25f, 0.25f, 0.3f));

            if (Event.current.type == EventType.MouseDown && laneRect.Contains(Event.current.mousePosition))
            {
                NoteData clickedNote = null;
                if (currentMap?.notes != null)
                {
                    foreach (var n in currentMap.notes)
                    {
                        if (n.lane != lane) continue;

                        float noteYRelative = (n.time / (60f / Mathf.Max(currentMap.bpm, 1f) / Mathf.Clamp(Mathf.RoundToInt(timelineZoom * 4), 1, 16))) * lineHeight;
                        float noteYScreen = y + noteYRelative - y; 
                        float noteHeight = lineHeight;
                        if (n.type == "hold")
                            noteHeight = (n.requiredHoldTime / (60f / Mathf.Max(currentMap.bpm, 1f) / Mathf.Clamp(Mathf.RoundToInt(timelineZoom * 4), 1, 16))) * lineHeight;

                        Rect noteRect = new Rect(x + 2, noteYScreen + 2, laneWidth - 4, noteHeight);
                        if (noteRect.Contains(Event.current.mousePosition))
                        {
                            clickedNote = n;
                            break;
                        }
                    }
                }

                selectedNote = clickedNote;
                selectedEvent = null;

                if (Event.current.button == 0)
                {
                    if (clickedNote == null) ShowNoteContextMenu(time, lane, null);
                }
                else if (Event.current.button == 1)
                {
                    ShowNoteContextMenu(time, lane, clickedNote);
                }

                Event.current.Use();
            }
        }

        float eventLaneX = 100 + laneWidth * 4;
        Rect eventRect = new Rect(eventLaneX + 2, y + 2, eventLaneWidth - 4, lineHeight - 4);

        EventData evtData = currentMap?.events?.Find(e => Mathf.Abs(e.time - time) < 0.001f);

        Color eventRectColor = (evtData != null) ? eventColor * new Color(1, 1, 1, 0.5f) : new Color(0.2f, 0.3f, 0.2f, 0.3f);
        EditorGUI.DrawRect(eventRect, eventRectColor);

        if (Event.current.type == EventType.MouseDown && eventRect.Contains(Event.current.mousePosition))
        {
            if (Event.current.button == 0)
            {
                selectedEvent = evtData;
                selectedNote = null;
                if (evtData == null) ShowEventContextMenu(time, null);
            }
            else if (Event.current.button == 1)
            {
                ShowEventContextMenu(time, evtData);
            }
            Event.current.Use();
        }
    }
    
    private void DrawNoteOnTimeline(NoteData note, float timelineAreaY, float lineHeight, float timeStep)
    {
        float noteYRelative = (note.time / timeStep) * lineHeight;
        float noteYScreen = timelineAreaY + noteYRelative;

        float x = 100 + note.lane * laneWidth;
        float w = laneWidth - 4;
        float h = lineHeight - 4;

        Rect noteRect = new Rect(x + 2, noteYScreen + 2, w, h);

        if (note.type == "hold")
        {
            float holdLength = (note.requiredHoldTime / timeStep) * lineHeight;
            Rect holdRect = new Rect(x + 2, noteYScreen + 2, w, holdLength);
            
            Color holdBodyColor = holdColor * new Color(1, 1, 1, 0.8f);
            EditorGUI.DrawRect(holdRect, holdBodyColor);
            
            EditorGUI.DrawRect(noteRect, holdColor);
            
            if (selectedNote == note)
            {
                EditorGUI.DrawRect(new Rect(holdRect.x, holdRect.y, holdRect.width, holdRect.height), new Color(1f, 1f, 0f, 0.2f));
                EditorGUI.DrawRect(new Rect(holdRect.x, holdRect.y, holdRect.width, 2f), Color.yellow);
                EditorGUI.DrawRect(new Rect(holdRect.x, holdRect.yMax - 2f, holdRect.width, 2f), Color.yellow);
            }
        }
        else
        {
            EditorGUI.DrawRect(noteRect, tapColor);

            if (selectedNote == note)
            {
                EditorGUI.DrawRect(new Rect(noteRect.x, noteRect.y, noteRect.width, 3f), Color.yellow);
            }
        }
        
        GUIStyle labelStyle = new GUIStyle(EditorStyles.whiteLabel);
        labelStyle.alignment = TextAnchor.MiddleCenter;
        GUI.Label(noteRect, note.type == "hold" ? "=" : "○", labelStyle);
    }
    
    private void DrawEventOnTimeline(EventData evt, float timelineAreaY, float lineHeight, float timeStep)
    {
        float eventYRelative = (evt.time / timeStep) * lineHeight;
        float eventYScreen = timelineAreaY + eventYRelative;

        float eventLaneX = 100 + laneWidth * 4;
        float eventLaneWidth = 100f;
        float w = eventLaneWidth - 4;
        float h = lineHeight - 4;

        Rect eventRect = new Rect(eventLaneX + 2, eventYScreen + 2, w, h);
        
        EditorGUI.DrawRect(eventRect, eventColor);
        
        GUIStyle labelStyle = new GUIStyle(EditorStyles.whiteLabel);
        labelStyle.alignment = TextAnchor.MiddleCenter;
        GUI.Label(eventRect, evt.type.Replace("Spawn", ""), labelStyle);
        
        if (selectedEvent == evt)
        {
            EditorGUI.DrawRect(new Rect(eventRect.x, eventRect.y, eventRect.width, 3f), Color.yellow);
        }
    }

    private void DrawCurrentTimeLine(float timelineAreaY, float lineHeight, float timeStep)
    {
        float yPosRelative = (currentTime / timeStep) * lineHeight;
        float yPosScreen = timelineAreaY + yPosRelative;
        
        EditorGUI.DrawRect(new Rect(0, yPosScreen, position.width, 2f), Color.red);
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.normal.textColor = Color.red;
        labelStyle.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(5, yPosScreen + 2f, 200, 20), $"current time: {currentTime:F2}s", labelStyle);
    }

    private void DrawMusicOffsetLine(float timelineAreaY, float lineHeight, float timeStep)
    {
        float musicStartTime = currentMap.offset + currentMap.musicOffset;
        if (musicStartTime < 0) return;

        float yPosRelative = (musicStartTime / timeStep) * lineHeight;
        float yPosScreen = timelineAreaY + yPosRelative;
        
        EditorGUI.DrawRect(new Rect(0, yPosScreen, position.width, 2f), Color.yellow);
        
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.normal.textColor = Color.yellow;
        labelStyle.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(5, yPosScreen - 15f, 200, 20), $"music start: {musicStartTime:F2}s", labelStyle);
    }

    private void DrawMapStartLine(float timelineAreaY, float lineHeight, float timeStep)
    {
        float mapStartTime = currentMap.offset;
        if (mapStartTime < 0) return;

        float yPosRelative = (mapStartTime / timeStep) * lineHeight;
        float yPosScreen = timelineAreaY + yPosRelative;
        
        EditorGUI.DrawRect(new Rect(0, yPosScreen, position.width, 2f), Color.green);
        
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.normal.textColor = Color.green;
        labelStyle.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(5, yPosScreen + 5f, 200, 20), $"map start: {mapStartTime:F2}s", labelStyle);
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
        
        float beatDuration = 60f / Mathf.Max(currentMap.bpm, 1f);
        int subdivisions = Mathf.Clamp(Mathf.RoundToInt(timelineZoom * 4), 1, 16);
        float timeStep = beatDuration / subdivisions;
        time = Mathf.Round(time / timeStep) * timeStep;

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

        float beatDuration = 60f / Mathf.Max(currentMap.bpm, 1f);
        int subdivisions = Mathf.Clamp(Mathf.RoundToInt(timelineZoom * 4), 1, 16);
        float timeStep = beatDuration / subdivisions;
        time = Mathf.Round(time / timeStep) * timeStep;
        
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
        GUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(300));
        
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
        
        EditorGUI.BeginChangeCheck();
        selectedNote.time = EditorGUILayout.FloatField("time", selectedNote.time);
        if (EditorGUI.EndChangeCheck())
        {
            currentMap.notes = currentMap.notes.OrderBy(n => n.time).ToList();
        }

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
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("judgment zones (ms)", EditorStyles.boldLabel);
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
        
        EditorGUI.BeginChangeCheck();
        selectedEvent.time = EditorGUILayout.FloatField("Time", selectedEvent.time);
        if (EditorGUI.EndChangeCheck())
        {
            currentMap.events = currentMap.events.OrderBy(e => e.time).ToList();
        }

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
        currentMap.offset = EditorGUILayout.FloatField("map offset (s)", currentMap.offset);
        currentMap.musicOffset = EditorGUILayout.FloatField("music offset (s)", currentMap.musicOffset);
        
        EditorGUILayout.HelpBox(
            "Map Offset: Atraso geral para o início das notas.\n" +
            "Music Offset: Atraso da música em relação ao map offset.\n\n" +
            "A música começa em: " + (currentMap.offset + currentMap.musicOffset).ToString("F2") + "s", 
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
            
            try 
            {
                currentMap = JsonUtility.FromJson<MapData>(json);
            }
            catch (System.Exception e)
            {
                EditorUtility.DisplayDialog("Load Error", "Failed to load map data. Check the file format. Error: " + e.Message, "OK");
                return;
            }
            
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
        if (currentSong != null && currentMap != null)
        {
            previewAudioSource.clip = currentSong;
            float audioTime = Mathf.Max(0f, currentTime - currentMap.musicOffset);
            
            if (audioTime >= currentSong.length)
            {
                audioTime = 0f;
                currentTime = currentMap.musicOffset;
            }
            
            previewAudioSource.time = audioTime;
            previewAudioSource.Play();
            isPlaying = true;
        }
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

