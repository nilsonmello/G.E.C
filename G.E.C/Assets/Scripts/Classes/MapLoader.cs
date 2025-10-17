using UnityEngine;
using System.IO;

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
            Debug.Log($"Map saved successfully: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error saving map: {e.Message}");
        }
    }
}