using System;
using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private double SecondsToFinishCombo;
    [SerializeField] private TweenBehaviours comboMultiplierTween;
    [SerializeField] private TweenBehaviours scoreTween;
    [SerializeField] private TweenBehaviours livesTween;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;

    public long TotalScore { get; private set; } = 0;
    public long ComboScore { get; private set; } = 0;
    public long ComboMultiplier { get; private set; } = 0;
    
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
        ComboMultiplier++;
        comboText.text = $"x{ComboMultiplier.ToString()}";
        comboMultiplierTween.ScaleUpText();
        
        _comboTimer.Restart();
    }

    public void ComboFinished()
    {
        ComboScore *= ComboMultiplier;
        AddToTotalScore(ComboScore);
        
        ComboMultiplier = 0;
        ComboScore = 0;
        comboText.text = $"x{ComboMultiplier.ToString()}";
        comboMultiplierTween.ResetTextScale();
        
        _comboTimer.Restart();
    }

    private void AddToTotalScore(long score)
    {
        TotalScore += score;
        scoreText.text = TotalScore.ToString();
        scoreTween.PunchOutText();
    }
}
