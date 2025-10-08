using UnityEngine;
using System.Collections.Generic;

public class RhythmManager : MonoBehaviour
{
    public float bpm = 120f;
    public float missThreshold = 0.3f;
    public int perfectScore = 100;
    public int goodScore = 50;
    public int combo = 0;
    public int score = 0;
    public List<RhythmKeyButton> keyButtons = new List<RhythmKeyButton>();

    private float beatInterval;
    private float songPosition;
    private bool isPlaying = false;

    private void Start()
    {
        beatInterval = 60f / bpm;
        RhythmKeyButton[] buttons = FindObjectsByType<RhythmKeyButton>(FindObjectsSortMode.None);
        keyButtons.AddRange(buttons);
    }

    private void Update()
    {
        if (isPlaying)
        {
            songPosition += Time.deltaTime;
        }
    }

    public void StartGame()
    {
        isPlaying = true;
        songPosition = 0f;
        combo = 0;
        score = 0;
    }

    public void RegisterHit(RhythmHitType hitType)
    {
        combo++;
        
        switch (hitType)
        {
            case RhythmHitType.Perfect:
                score += (int)(perfectScore * (combo / 10f + 1));
                break;
            case RhythmHitType.Good:
                score += (int)(goodScore * (combo / 10f + 1));
                break;
            case RhythmHitType.Miss:
                combo = 0;
                break;
        }
        
        UpdateUI();
    }

    public void RegisterMiss()
    {
        combo = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        Debug.Log($"Score: {score} | Combo: {combo}x");
    }

    public float GetCurrentSongTime()
    {
        return songPosition;
    }
}