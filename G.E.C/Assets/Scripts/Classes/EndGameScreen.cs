using UnityEngine;
using UnityEngine.UI; 
using TMPro;
using System.Collections.Generic;

public class EndGameScreen : MenuScreen
{
    [Header("End Game UI")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalComboText;
    public Image finalRankImage; 
    public TMP_InputField nameInputField;
    public Button saveButton;
    private RankSpriteMapper rankMapper;

    [Header("High Score UI")]
    public Transform contentParent;
    public GameObject scoreEntryPrefab;

    private bool hasSaved = false;
    private int nameLength = 12;
    public TextMeshProUGUI warningText;
    protected new void Awake()
    {
        base.Awake();
        rankMapper = GetComponent<RankSpriteMapper>();
        if (rankMapper == null)
        {
            Debug.LogError("rankspritemapper component not found");
        }
    }

    private void Update()
    {
        // if(Input.GetKeyDown(KeyCode.L))
        // {
        //     SaveManager.ClearScores();
        // }
    }

    public override void OnShow()
    {
        base.OnShow();

        MenuManager manager = MenuManager.Instance;
        finalScoreText.text = $"Score: {manager.finalScore:N0}";
        finalComboText.text = $"Max Combo: {manager.finalMaxCombo}";
        
        UpdateRankDisplay(manager.finalRank, finalRankImage, null); 
        
        nameInputField.text = "";
        hasSaved = false;
        saveButton.interactable = true;
        
        DisplayHighScores();
    }

    private void UpdateRankDisplay(string rank, Image targetImage, TextMeshProUGUI rankText)
    {
        if (targetImage == null || rankMapper == null) return;

        Sprite rankSprite = rankMapper.GetSpriteForRank(rank);
        
        if (rankSprite != null)
        {
            targetImage.sprite = rankSprite;
            targetImage.enabled = true;
            if (rankText != null) rankText.enabled = false; 
        }
        else
        {
            targetImage.enabled = false;
            if (rankText != null)
            {
                rankText.text = rank;
                rankText.enabled = true;
            }
        }
    }

    public void OnSaveScoreButtonPressed()
    {
        if (hasSaved) return;


        string playerName = string.IsNullOrEmpty(nameInputField.text) ? "Anon" : nameInputField.text;
        warningText.enabled = true;

        if (playerName.Length > nameLength)
        {
            warningText.text = "Player name too long.";
            return;
        }
        else
        {
            warningText.text = "Sucessfully saved score";
        }

        MenuManager manager = MenuManager.Instance;
        SaveManager.AddNewScore(playerName, manager.finalScore, manager.finalMaxCombo, manager.finalRank);

        DisplayHighScores();

        saveButton.interactable = false;
        hasSaved = true;
        warningText.enabled = false;
    }

    private void DisplayHighScores()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        List<ScoreEntry> scores = SaveManager.LoadScores();

        if (scoreEntryPrefab == null) 
        {
            Debug.LogError("scoreEntryPrefab is not assigned in EndGameScreen.");
            return;
        }

        int rank = 1;
        foreach (var entry in scores)
        {
            GameObject entryObj = Instantiate(scoreEntryPrefab, contentParent);
            
            TextMeshProUGUI[] texts = entryObj.GetComponentsInChildren<TextMeshProUGUI>(true);
            
            Image rankImage = entryObj.GetComponentInChildren<Image>(true); 
            TextMeshProUGUI rankTextComponent = (texts.Length >= 5) ? texts[4] : null;

            if (texts.Length >= 4) 
            {
                texts[0].text = rank.ToString();
                texts[1].text = entry.playerName;
                texts[2].text = entry.score.ToString("N0");
                texts[3].text = entry.maxCombo.ToString();
            }
            
            if (rankImage != null)
            {
                rankImage.enabled = false;
            }

            if (rankTextComponent != null)
            {
                rankTextComponent.text = entry.rank; 
                rankTextComponent.enabled = true;
            }
            
            rank++;
        }
    }
}