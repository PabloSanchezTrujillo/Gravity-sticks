using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ButtonsActions : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform buttonText;
    [SerializeField] private GameObject highscoresCanvas;
    [SerializeField] private float scalingFactor;
    [SerializeField] private float scalingTime;
    [SerializeField] private SaveScoreManager saveScoreManager;

    private LTDescr leanTweenScaling;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        leanTweenScaling = LeanTween.scale(buttonText, new Vector2(scalingFactor, scalingFactor), scalingTime)
            .setEase(LeanTweenType.linear)
            .setLoopPingPong()
            .setIgnoreTimeScale(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        leanTweenScaling?.reset();
        
        LeanTween.scale(buttonText, new Vector2(1, 1), 0.1f)
            .setEase(LeanTweenType.linear)
            .setIgnoreTimeScale(true);
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
        
        SaveScoreManager.Instance.SaveScore();
    }
    
    public void ExitToMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
        
        SaveScoreManager.Instance.SaveScore();
    }
    
    public void PlayGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(1);
    }
    
    public void ShowHighscores()
    {
        highscoresCanvas.SetActive(true);
    }

    public void HideHighscores()
    {
        highscoresCanvas.SetActive(false);
    }
}
