using System.Collections;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class PopupContinue : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI textScore;
    public CanvasGroup canvasGroup;
    public GameObject btnNoThanks;
    public GameObject popupBg;
    public GameObject iconAds;
    public TextMeshProUGUI textBest;
    public TextMeshProUGUI textTurn;
    public GameObject buttonContinue;

    private bool isClick;
    private readonly float animationDuration = 0.15f;

    public void UIReset()
    {
        if (canvasGroup != null)
            canvasGroup.DOFade(0f, 0f);
        if (btnNoThanks != null)
            btnNoThanks.transform.DOScale(0f, 0f);
        if (popupBg != null)
            popupBg.transform.DOScale(0f, 0f);
    }

    public void Open()
    {
        isClick = false;
        SoundManager.Instance?.PlayEffect(SoundList.sound_continue_sfx_default);

        if (iconAds != null)
            iconAds.SetActive(false);

        CtrGame.Instance.isGameOver = true;

        if (textTurn != null)
            textTurn.text = $"Turn {CtrGame.Instance.turnCount}";
        if (textScore != null)
            textScore.text = "0";

        gameObject.SetActive(true);

        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(1f, animationDuration).SetEase(Ease.OutCubic);
        }

        if (popupBg != null)
        {
            popupBg.transform.DOKill();
            popupBg.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
        }

        StartCoroutine(ScoreAnimCo());
    }

    public void Close()
    {
        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(0f, animationDuration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
    }

    private IEnumerator ScoreAnimCo()
    {
        int score = 0;
        int targetScore = PlayManager.Instance.score;
        float time = 0.5f;

        DOTween.To(() => score, x => score = x, targetScore, time).SetEase(Ease.Linear);
        SoundManager.Instance?.PlayEffectLoop(SoundList.sound_result_sfx_score);

        while (time > 0)
        {
            time -= Time.deltaTime;
            if (textScore != null)
                textScore.text = Utility.ChangeThousandsSeparator(score);
            yield return null;
        }

        SoundManager.Instance?.StopEffectLoop();

        if (textScore != null)
            textScore.text = Utility.ChangeThousandsSeparator(targetScore);

        yield return new WaitForSeconds(1f);

        if (btnNoThanks != null)
            btnNoThanks.transform.DOScale(1f, 0.25f).SetEase(Ease.OutCubic);
        if (iconAds != null)
            iconAds.SetActive(true);
    }

    public void Click_Continue()
    {
        if (isClick) return;
        isClick = true;

        ADManager.Instance?.ShowRewardedAd((reward) =>
        {
            if (reward != null)
            {
                CtrGame.Instance?.Continue();
                Close();
            }
            else
            {
                isClick = false;
                if (buttonContinue != null)
                    buttonContinue.SetActive(true);
            }
        });

        if (buttonContinue != null)
            buttonContinue.SetActive(false);
    }

    public void Click_NoThanks()
    {
        PlayManager.Instance?.LoadScene(Data.scene_result);
        Close();
    }
}