using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class AllClear : MonoBehaviour
{
    [Header("UI Elements")]
    public Image textAllClear;
    public TextMeshProUGUI textScore;

    private readonly float animationDuration = 0.2f;

    public void UIReset()
    {
        transform.DOScale(0f, 0f);
        if (textAllClear != null)
            textAllClear.transform.DOScale(0f, 0f);
        if (textScore != null)
            textScore.transform.DOScale(0f, 0f);
    }

    public void Show()
    {
        transform.DOScale(1f, animationDuration).SetEase(Ease.OutBack);
        gameObject.SetActive(true);
        
        if (textScore != null)
            textScore.text = "+100";
    }
}