using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;

public static class SaveManager
{
    private const string HighScoresKey = "RhythmGameHighScores";
    private const int MaxEntries = 10;
    private const int MaxNameLength = 12;

    public static SaveResult AddNewScore(string name, int score, int maxCombo, string rank)
    {
        if (string.IsNullOrWhiteSpace(name))
            return new SaveResult(false, "O nome não pode estar vazio.");

        if (name.Length > MaxNameLength)
            return new SaveResult(false, $"O nome ultrapassa o limite de {MaxNameLength} caracteres.");

        List<ScoreEntry> scores = LoadScores() ?? new List<ScoreEntry>();
        scores.RemoveAll(s => s == null || string.IsNullOrEmpty(s.playerName));

        ScoreEntry newEntry = new ScoreEntry(name, score, maxCombo, rank);
        scores.Add(newEntry);

        scores = scores.OrderByDescending(s => s.score)
                       .ThenByDescending(s => s.maxCombo)
                       .Take(MaxEntries)
                       .ToList();

        SaveScores(scores);

        return new SaveResult(true, "Pontuação salva com sucesso!");
    }

    public static List<ScoreEntry> LoadScores()
    {
        if (PlayerPrefs.HasKey(HighScoresKey))
        {
            try
            {
                string json = PlayerPrefs.GetString(HighScoresKey);
                if (string.IsNullOrEmpty(json))
                    return new List<ScoreEntry>();

                HighScoresWrapper wrapper = JsonUtility.FromJson<HighScoresWrapper>(json);
                if (wrapper == null || wrapper.scores == null)
                    return new List<ScoreEntry>();

                return wrapper.scores
                    .Where(s => s != null)
                    .OrderByDescending(s => s.score)
                    .ThenByDescending(s => s.maxCombo)
                    .Take(MaxEntries)
                    .ToList();
            }
            catch (Exception e)
            {
                Debug.LogError($"fail to load save: {e.Message}");
                return new List<ScoreEntry>();
            }
        }

        return new List<ScoreEntry>();
    }

    private static void SaveScores(List<ScoreEntry> scores)
    {
        try
        {
            HighScoresWrapper wrapper = new HighScoresWrapper { scores = scores };
            string json = JsonUtility.ToJson(wrapper, true);

            PlayerPrefs.SetString(HighScoresKey, json);
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogError($"fail to save points: {e.Message}");
        }
    }

    public static void ClearAllScores()
    {
        if (PlayerPrefs.HasKey(HighScoresKey))
        {
            PlayerPrefs.DeleteKey(HighScoresKey);
            PlayerPrefs.Save();
        }
    }
}

[Serializable]
public class HighScoresWrapper
{
    public List<ScoreEntry> scores = new List<ScoreEntry>();
}

public struct SaveResult
{
    public bool success;
    public string message;

    public SaveResult(bool success, string message)
    {
        this.success = success;
        this.message = message;
    }
}