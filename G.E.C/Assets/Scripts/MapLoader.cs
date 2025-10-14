using UnityEngine;
using System.IO;

public static class MapLoader
{
    public static MapData LoadMap(string mapFileName)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, mapFileName);

        if (!File.Exists(filePath))
        {
            Debug.LogError($"file not found: {filePath}");
            return null;
        }

        string json = File.ReadAllText(filePath);
        MapData mapData = JsonUtility.FromJson<MapData>(json);

        return mapData;
    }
}