using UnityEngine;
using System.IO;
using System.Linq;

public static class MapLoader
{
    public static MapData LoadMap(string mapFileName)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, mapFileName);

        if (!File.Exists(filePath))
        {
            Debug.LogError($"File not found: {filePath}");
            return null;
        }

        try
        {
            string json = File.ReadAllText(filePath);
            MapData mapData = JsonUtility.FromJson<MapData>(json);
            
            if (mapData.musicOffset == 0 && mapData.notes != null && mapData.notes.Count > 0)
            {
                float firstNoteTime = mapData.notes.Min(n => n.time);
                mapData.musicOffset = Mathf.Max(0, firstNoteTime - 2f);
            }

            
            return mapData;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error loading map: {e.Message}");
            return null;
        }
    }

    public static void SaveMap(MapData mapData, string filePath)
    {
        try
        {
            string json = JsonUtility.ToJson(mapData, true);
            File.WriteAllText(filePath, json);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error saving map: {e.Message}");
        }
    }
}