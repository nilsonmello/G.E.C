using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;

public static class SaveManager
{
    private const string HighScoresKey = "RhythmGameHighScores";
    private const int MaxEntries = 10;

    public static void AddNewScore(string name, int score, int maxCombo, string _)
    {
        List<ScoreEntry> scores = LoadScores();

        ScoreEntry newEntry = new ScoreEntry(name, score, maxCombo, "");
        scores.Add(newEntry);

        scores = scores.OrderByDescending(s => s.score)
                       .ThenByDescending(s => s.maxCombo)
                       .ToList();

        if (scores.Count > MaxEntries)
            scores.RemoveRange(MaxEntries, scores.Count - MaxEntries);

        for (int i = 0; i < scores.Count; i++)
        {
            scores[i].rank = GetRankFromPosition(i, scores.Count);
        }

        SaveScores(scores);
    }

    private static string GetRankFromPosition(int index, int total)
    {
        float percentile = 1f - ((float)index / (float)Mathf.Max(1, total - 1)); 

        if (percentile >= 0.9f) return "S";
        if (percentile >= 0.75f) return "A";
        if (percentile >= 0.5f) return "B";
        if (percentile >= 0.25f) return "C";
        return "D";
    }

    public static List<ScoreEntry> LoadScores()
    {
        if (PlayerPrefs.HasKey(HighScoresKey))
        {
            try
            {
                string json = PlayerPrefs.GetString(HighScoresKey);
                HighScoresWrapper wrapper = JsonUtility.FromJson<HighScoresWrapper>(json);
                return wrapper?.scores ?? new List<ScoreEntry>();
            }
            catch (Exception e)
            {
                Debug.LogError($"error loading high scores: {e.Message}");
                return new List<ScoreEntry>();
            }
        }
        return new List<ScoreEntry>();
    }

    private static void SaveScores(List<ScoreEntry> scores)
    {
        HighScoresWrapper wrapper = new HighScoresWrapper { scores = scores };
        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(HighScoresKey, json);
        PlayerPrefs.Save();
    }

    public static void ClearScores()
    {
        if (PlayerPrefs.HasKey(HighScoresKey))
        {
            PlayerPrefs.DeleteKey(HighScoresKey);
            PlayerPrefs.Save();
            Debug.Log("Todos os scores foram limpos com sucesso.");
        }
        else
        {
            Debug.Log("Nenhum score encontrado para limpar.");
        }
    }
}

[Serializable]
public class HighScoresWrapper
{
    public List<ScoreEntry> scores = new List<ScoreEntry>();
}
