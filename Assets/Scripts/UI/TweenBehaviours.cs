using UnityEngine;

public class TweenBehaviours : MonoBehaviour
{
    [SerializeField] private float scalingFactor;
    [SerializeField] private float quickTween = 0.2f;
    [SerializeField] private float normalTween = 0.5f;
    [SerializeField] private int maxRotationAngle;
    [SerializeField] private LeanTweenType tweenType;
    [SerializeField] private LeanTweenType resetTweenType;
    
    private RectTransform rectTransform;
    private Vector2 currentScale;
    private Vector3 initialScale;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        initialScale = rectTransform.localScale;
        currentScale = rectTransform.localScale;
    }

    public void ScaleUpText()
    {
        Vector2 newScale = currentScale + new Vector2(scalingFactor, scalingFactor);
        float randomRot = Random.Range(-maxRotationAngle, maxRotationAngle);
        Vector3 rotation = new Vector3(0, 0, randomRot);
        
        LeanTween.scale(rectTransform, newScale, normalTween).setEase(tweenType);
        LeanTween.rotateZ(gameObject, randomRot, quickTween);
        
        currentScale = rectTransform.localScale;
    }

    public void ScaleDownText()
    {
        Vector2 newScale = currentScale - new Vector2(scalingFactor, scalingFactor);
        LeanTween.scale(rectTransform, newScale, quickTween).setLoopPingPong(1);
    }

    public void ResetTextScale()
    {
        LeanTween.scale(rectTransform, initialScale, normalTween).setEase(resetTweenType);
        LeanTween.rotateZ(gameObject, 0, quickTween);
        
        currentScale = rectTransform.localScale;
    }
    
    public void PunchOutText()
    {
        Vector2 newScale = currentScale + new Vector2(scalingFactor, scalingFactor);
        LeanTween.scale(rectTransform, newScale, normalTween).setEase(LeanTweenType.punch);
    }
}
