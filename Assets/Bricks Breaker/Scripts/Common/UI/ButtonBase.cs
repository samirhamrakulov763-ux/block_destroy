using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

public class ButtonBase : Button, IPointerDownHandler, IPointerUpHandler
{
    public bool isOtherTarget = false;
    private Transform target;
    
    [Header("Speed Settings")]
    public bool isSpeedButton = false;

    void Awake()
    {
        if (isOtherTarget)
        {
            target = transform.GetChild(0);
        }
        else
        {
            target = transform;
        }
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (target != null)
        {
            target.transform.DOKill();
            target.transform.DOScale(0.95f, 0.1f).SetEase(Ease.OutCubic).SetUpdate(true);
        }
        
        if (isSpeedButton && CtrGame.Instance != null)  // Instance с большой буквы
        {
            CtrGame.Instance.OnSpeedButtonDown();
        }
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (target != null)
        {
            target.transform.DOKill();
            target.transform.DOScale(1f, 0.4f).SetEase(Ease.OutElastic).SetUpdate(true);
        }
        
        if (isSpeedButton && CtrGame.Instance != null)  // Instance с большой буквы
        {
            CtrGame.Instance.OnSpeedButtonUp();
        }
    }
}