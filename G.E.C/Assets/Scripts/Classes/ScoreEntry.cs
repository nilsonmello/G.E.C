using System;

[Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
    public int maxCombo;
    public string rank;
    public string date;

    public ScoreEntry(string name, int score, int combo, string rank)
    {
        this.playerName = name;
        this.score = score;
        this.maxCombo = combo;
        this.rank = string.IsNullOrEmpty(rank) ? "D" : rank.Trim().ToUpper();
        this.date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
