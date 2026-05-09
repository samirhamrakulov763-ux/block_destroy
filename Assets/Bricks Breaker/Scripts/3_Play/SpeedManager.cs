using UnityEngine;
using DG.Tweening;

public class SpeedManager : MonoBehaviour
{
    public static SpeedManager Instance { get; private set; }

    [Header("Speed Settings")]
    public float normalTimeScale = 1f;
    public float fastTimeScale = 2f;

    [Header("UI")]
    public GameObject speedButton;
    public GameObject speedIndicator;

    public bool isFastMode { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (speedIndicator != null)
            speedIndicator.SetActive(false);

        Time.timeScale = normalTimeScale;
    }

    public void StartFastSpeed()
    {
        if (isFastMode) return;

        isFastMode = true;
        Time.timeScale = fastTimeScale;

        if (speedButton != null)
        {
            speedButton.transform.DOKill();
            speedButton.transform.DOScale(0.85f, 0.1f).SetEase(Ease.OutCubic);
        }

        if (speedIndicator != null)
        {
            speedIndicator.SetActive(true);
            speedIndicator.transform.DOKill();
            speedIndicator.transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutBack).From(0f);
        }
    }

    public void StopFastSpeed()
    {
        if (!isFastMode) return;

        isFastMode = false;
        Time.timeScale = normalTimeScale;

        if (speedButton != null)
        {
            speedButton.transform.DOKill();
            speedButton.transform.DOScale(1f, 0.1f).SetEase(Ease.OutCubic);
        }

        if (speedIndicator != null)
        {
            speedIndicator.transform.DOKill();
            speedIndicator.transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).OnComplete(() =>
            {
                if (speedIndicator != null)
                    speedIndicator.SetActive(false);
            });
        }
    }

    public void ToggleSpeed()
    {
        if (isFastMode)
            StopFastSpeed();
        else
            StartFastSpeed();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause && isFastMode)
            StopFastSpeed();
    }

    private void OnDestroy()
    {
        Time.timeScale = normalTimeScale;
    }
}