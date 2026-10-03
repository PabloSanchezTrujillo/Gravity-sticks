using System;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private double SecondsToFinishCombo;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;

    public long TotalScore { get; private set; } = 0;
    public long ComboScore { get; private set; } = 0;
    public long Combo { get; private set; } = 0;
    
    private Timer _comboTimer;

    private void Awake()
    {
        _comboTimer.duration = SecondsToFinishCombo;
        _comboTimer.repeats = false;
    }

    private void Update()
    {
        if (_comboTimer.HasExpired)
        {
            ComboFinished();
        }
    }

    public void AddToCombo(int enemyAddScore)
    {
        ComboScore += enemyAddScore;
        Combo++;
        comboText.text = $"x{Combo.ToString()}";
        
        _comboTimer.Restart();
    }

    private void ComboFinished()
    {
        ComboScore *= Combo;
        AddToTotalScore(ComboScore);
        
        Combo = 0;
        ComboScore = 0;
        comboText.text = $"x{Combo.ToString()}";
    }

    private void AddToTotalScore(long score)
    {
        TotalScore += score;
        scoreText.text = TotalScore.ToString();
    }
}
