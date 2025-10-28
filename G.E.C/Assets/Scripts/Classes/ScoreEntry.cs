using System;

[Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
    public int maxCombo;
    public string rank;
    public DateTime date;

    public ScoreEntry(string name, int score, int combo, string rank)
    {
        this.playerName = name;
        this.score = score;
        this.maxCombo = combo;
        this.rank = rank;
        this.date = DateTime.Now;
    }
}
