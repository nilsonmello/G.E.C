using UnityEngine;

public static class RankCalculator
{

    public static string GetRank(int totalTargets, int hits, int maxCombo)
    {
        if (totalTargets <= 0) return "D";

        float accuracy = (float)hits / totalTargets;
        
        float comboFactor = Mathf.Pow((float)maxCombo / totalTargets, 1.5f);

        float finalScore = (0.9f * accuracy) + (0.1f * comboFactor);

        if (finalScore >= 0.95f) return "S";
        if (finalScore >= 0.90f) return "A";
        if (finalScore >= 0.80f) return "B";
        if (finalScore >= 0.70f) return "C";
        if (finalScore >= 0.60f) return "D";
        
        return "D";
    }
}