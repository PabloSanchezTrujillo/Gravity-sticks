using System;
using UnityEngine;

public class TweenComboMultiplier : MonoBehaviour
{
    [SerializeField] private float scalingFactor;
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
        LeanTween.scale(rectTransform, newScale, 0.5f).setEase(tweenType);
        
        currentScale = rectTransform.localScale;
    }

    public void ResetTextScale()
    {
        LeanTween.scale(rectTransform, initialScale, 0.5f).setEase(resetTweenType);
        
        currentScale = rectTransform.localScale;
    }
    
    public void PunchOutText()
    {
        Vector2 newScale = currentScale + new Vector2(scalingFactor, scalingFactor);
        LeanTween.scale(rectTransform, newScale, 0.5f).setEase(LeanTweenType.punch);
    }
}
