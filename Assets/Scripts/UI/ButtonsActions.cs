using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ButtonsActions : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform buttonText;
    [SerializeField] private GameObject highscoresCanvas;
    [SerializeField] private float scalingFactor;
    [SerializeField] private float scalingTime;

    private LTDescr _leanTweenScaling;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        _leanTweenScaling = LeanTween.scale(buttonText, new Vector2(scalingFactor, scalingFactor), scalingTime)
            .setEase(LeanTweenType.linear)
            .setLoopPingPong()
            .setIgnoreTimeScale(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _leanTweenScaling?.reset();
        
        LeanTween.scale(buttonText, new Vector2(1, 1), 0.1f)
            .setEase(LeanTweenType.linear)
            .setIgnoreTimeScale(true);
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
    
    public void ExitToMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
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
