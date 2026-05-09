using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class PanelStart : MonoBehaviour
{
    [Header("UI Elements")]
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI textTurnScore;
    public Image replayLight;
    public GameObject iconAds;

    private bool isClick;
    private readonly float animationDuration = 0.2f;

    public void UIReset()
    {
        if (canvasGroup != null)
        {
            canvasGroup.DOFade(0f, 0f);
        }

        if (transform != null)
        {
            transform.DOScale(0.9f, 0f);
        }
    }

    public void SetPanelStart()
    {
        if (GameData.Save_Turn < 50)
        {
            Click_Play();
            return;
        }

        if (replayLight != null)
        {
            replayLight.DOKill();
            replayLight.DOFade(1f, 0f);
            replayLight.DOFade(0f, 0.5f).SetEase(Ease.OutSine).SetLoops(-1, LoopType.Yoyo);
        }

        // Save game progress
        GameData.Save_Turn = GameData.Turn / 2;
        GameData.Save_Score = GameData.Score / 2;

        if (textTurnScore != null)
        {
            textTurnScore.text = $"<size=18>TURN</size> {GameData.Save_Turn} <size=18>SCORE</size> {GameData.Save_Score}";
        }

        if (gameObject != null)
        {
            gameObject.SetActive(true);
            transform.DOKill();
            transform.DOScale(1f, animationDuration).SetEase(Ease.OutBack);

            if (canvasGroup != null)
            {
                canvasGroup.DOKill();
                canvasGroup.DOFade(1f, animationDuration).SetEase(Ease.OutCubic);
            }
        }

        (PlayManager.Instance?.currentBase as CtrHome)?.SetHomeUI(false);
    }

    public void Close()
    {
        if (isClick || this == null || gameObject == null) return;

        isClick = true;

        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_close);

        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(0f, animationDuration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                if (this != null && gameObject != null)
                {
                    isClick = false;
                    gameObject.SetActive(false);

                    if (transform != null)
                    {
                        transform.DOKill();
                        transform.DOScale(0.9f, 0f);
                    }
                }
            });
        }

        (PlayManager.Instance?.currentBase as CtrHome)?.SetHomeUI(true);
    }

    public void Click_Replay()
    {
        if (isClick) return;
        isClick = true;

        // Uncomment when ads are ready
        // ADManager.Instance?.ShowRewardedAd(result =>
        // {
        //     if (result != null)
        //     {
        //         RePlay();
        //     }
        //     else
        //     {
        //         isClick = false;
        //     }
        // });

        RePlay();
    }

    private void RePlay()
    {
        PlayManager.Instance.isSaveGameStart = true;
        Click_Play();
    }

    public void Click_Play()
    {
        PlayManager.Instance?.LoadScene(Data.scene_play);

        SoundManager.Instance?.PlayEffect(SoundList.sound_home_btn_start);
        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_in);
    }
}