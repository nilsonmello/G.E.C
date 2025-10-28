using UnityEngine;
using TMPro;

public class ScoreSubmitter : MonoBehaviour
{
    [Header("Referências de UI")]
    public TMP_InputField nameInput;
    public TextMeshProUGUI feedbackText;

    [Header("Dados de teste")]
    public int testScore = 100000;
    public int testCombo = 150;
    public int testTotalTargets = 200;

    public void SubmitScore()
    {
        string playerName = nameInput.text;
        string rank = RankCalculator.GetRank(testTotalTargets, testCombo, testCombo);

        SaveResult result = SaveManager.AddNewScore(playerName, testScore, testCombo, rank);

        feedbackText.text = result.message;

        if (!result.success)
        {
            //feedbackText.color = Color.red;
        }
        else
        {
            nameInput.text = "";
        }
    }
}
