using System;
using System.IO;
using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEditor;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private double SecondsToFinishCombo;
    [SerializeField] private TweenBehaviours comboMultiplierTween;
    [SerializeField] private TweenBehaviours scoreTween;
    [SerializeField] private TweenBehaviours livesTween;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextAsset scoresFile;

    public long TotalScore { get; private set; }
    public long ComboScore { get; private set; }
    public long ComboMultiplier { get; private set; }
    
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
        AddToTotalScore(ComboScore * ComboMultiplier);
        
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
