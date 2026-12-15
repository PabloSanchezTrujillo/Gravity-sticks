using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    
    [SerializeField] private double SecondsToFinishCombo;
    [SerializeField] private TweenBehaviours comboMultiplierTween;
    [SerializeField] private TweenBehaviours scoreTween;
    [SerializeField] private TweenBehaviours livesTween;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextAsset scoresFile;

    public long TotalScore { get; private set; }
    private long ComboScore { get; set; }
    private long ComboMultiplier { get; set; }
    
    private Timer _comboTimer;
    
    private void Awake()
    {
        // Si ya existe otra instancia, esta sobra: se destruye
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;

        _comboTimer.duration = SecondsToFinishCombo;
        _comboTimer.repeats = false;
    }

    private void OnDestroy()
    {
        // Limpia la referencia si se destruye la instancia activa
        if (Instance == this)
            Instance = null;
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
