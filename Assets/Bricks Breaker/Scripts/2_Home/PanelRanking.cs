using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class PanelRanking : PanelBase
{
    [Header("UI References")]
    public CanvasGroup messageGroup;
    public TextMeshProUGUI messageText;
    public Button closeButton;

    [Header("Background Settings")]
    public GameObject backgroundObject;
    public RectTransform panelContainer;

    private Vector3 originalPanelScale;
    private CanvasGroup backgroundCanvasGroup;
    private readonly float animationDuration = 0.2f;

    private void Awake()
    {
        if (panelContainer != null)
            originalPanelScale = panelContainer.localScale;

        SetupBackground();
        SetupCloseButton();
        SetupMessage();
    }

    private void SetupBackground()
    {
        if (backgroundObject != null)
        {
            backgroundCanvasGroup = backgroundObject.GetComponent<CanvasGroup>();
            if (backgroundCanvasGroup == null)
                backgroundCanvasGroup = backgroundObject.AddComponent<CanvasGroup>();

            backgroundObject.SetActive(false);
            backgroundCanvasGroup.alpha = 0f;
        }

        if (panelContainer != null)
            panelContainer.gameObject.SetActive(false);
    }

    private void SetupCloseButton()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Close);
        }
    }

    private void SetupMessage()
    {
        if (messageGroup != null)
            messageGroup.alpha = 0f;

        if (messageText != null)
            messageText.text = "Temporarily Unavailable";
    }

    public void UIReset()
    {
        if (canvasGroup != null)
        {
            canvasGroup.transform.DOScale(0.95f, 0f);
            canvasGroup.DOFade(0f, 0f);
        }
    }

    public void ShowPanel()
    {
        gameObject.SetActive(true);

        // Show background
        if (backgroundObject != null && backgroundCanvasGroup != null)
        {
            backgroundObject.SetActive(true);
            backgroundCanvasGroup.DOKill();
            backgroundCanvasGroup.DOFade(1f, animationDuration).SetUpdate(true);
        }

        // Show panel
        if (panelContainer != null)
        {
            panelContainer.gameObject.SetActive(true);
            panelContainer.localScale = Vector3.zero;
            panelContainer.DOScale(originalPanelScale, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        // Canvas animation
        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.alpha = 0;
            canvasGroup.DOFade(1f, animationDuration).SetUpdate(true);
        }

        // Show message
        if (messageGroup != null)
        {
            messageGroup.DOKill();
            messageGroup.alpha = 0;
            messageGroup.DOFade(1f, 0.3f).SetDelay(animationDuration).SetUpdate(true);
        }
    }

    public override void Close()
    {
        // Hide background
        if (backgroundObject != null && backgroundCanvasGroup != null)
        {
            backgroundCanvasGroup.DOKill();
            backgroundCanvasGroup.DOFade(0f, animationDuration).SetUpdate(true).OnComplete(() =>
            {
                if (backgroundObject != null)
                    backgroundObject.SetActive(false);
            });
        }

        // Hide panel
        if (panelContainer != null)
        {
            panelContainer.DOKill();
            panelContainer.DOScale(0f, animationDuration).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
            {
                if (panelContainer != null)
                    panelContainer.gameObject.SetActive(false);
                base.Close();
            });
        }
        else
        {
            base.Close();
        }
    }

    public void OnBackgroundClick()
    {
        Close();
    }
}