using System;
using System.Collections.Generic;

[Serializable]
public class NoteData
{
    public float time;
    public int lane;
    public string type;
    public float duration;
    public float width = 100;
    public float height = 100;
    public float speed = 200;
    public float judgmentPerfect = 20;
    public float judgmentGood = 50;
    public float judgmentMiss = 400;
    public float requiredHoldTime = 0;

    public float horizontalAmplitude = 0f;
    public float horizontalFrequency = 0f;
}

[Serializable]
public class EventData
{
    public float time;
    public string type;
    public float height;
    public float duration;
}

[Serializable]
public class MapData
{
    public string song;
    public string songPath;
    public float bpm;
    public float offset;
    public float musicOffset;
    public List<NoteData> notes;
    public List<EventData> events;
}
