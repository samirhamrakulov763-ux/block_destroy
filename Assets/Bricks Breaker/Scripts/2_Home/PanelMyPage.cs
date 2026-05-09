using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class PanelMyPage : PanelBase
{
    [Header("Text Elements")]
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textBestScore;
    public TextMeshProUGUI textTurn;
    public TextMeshProUGUI textLevel;
    public TextMeshProUGUI textCountPlay;
    public TextMeshProUGUI textCountBreakBricks;
    public TextMeshProUGUI textCountAllClear;
    public TextMeshProUGUI textCountLuckyBonus;
    public TextMeshProUGUI textCountHighestCombo;

    [Header("UI Components")]
    public Slider sliderExpBar;
    public CanvasGroup myInfoGroup;
    public GameObject btnChange;
    public GameObject iconButtons;
    public PanelMyPageScroll panelMyPageScroll;

    private readonly float fadeDuration = 0.2f;

    public void SetMyPage()
    {
        textName.text = GameData.NickName;
        textBestScore.text = Utility.ChangeThousandsSeparator(GameData.BestScore);
        textTurn.text = $"TURN {GameData.BestTurn}";
        textCountPlay.text = Utility.ChangeThousandsSeparator(GameData.CountPlay);
        textCountBreakBricks.text = Utility.ChangeThousandsSeparator(GameData.CountBreakBricks);
        textCountAllClear.text = Utility.ChangeThousandsSeparator(GameData.CountAllClear);
        textCountLuckyBonus.text = Utility.ChangeThousandsSeparator(GameData.CountLuckyBonus);
        textCountHighestCombo.text = Utility.ChangeThousandsSeparator(GameData.CountHighestCombo);
        
        sliderExpBar.value = GameData.PlayerExp / GameData.PlayerMaxExp;
        textLevel.text = GameData.PlayerLevel.ToString();
    }

    public override void Open()
    {
        panelMyPageScroll.SetData();
        panelMyPageScroll.OffScroll();
        base.Open();
    }

    public void SetInfoGroup(bool value)
    {
        if (!value)
        {
            PlayManager.Instance?.commonUI?._CoinGem?.Show();

            myInfoGroup.DOKill();
            myInfoGroup.DOFade(0f, fadeDuration).SetEase(Ease.OutCubic);

            iconButtons.transform.DOKill();
            iconButtons.transform.DOScale(1f, fadeDuration).SetEase(Ease.OutBack);
        }
        else
        {
            PlayManager.Instance?.commonUI?._CoinGem?.Hide();

            iconButtons.transform.DOKill();
            iconButtons.transform.DOScale(0f, 0f);

            myInfoGroup.DOKill();
            myInfoGroup.DOFade(1f, 0.25f).SetEase(Ease.OutCubic);
        }

        btnChange.SetActive(value);
    }

    public void Click_ChangeIcon()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);

        SetInfoGroup(false);
        panelMyPageScroll.OnScroll();
    }

    public override void Close()
    {
        if (panelMyPageScroll.isOn)
        {
            panelMyPageScroll.OffScroll();
            SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_close);
        }
        else
        {
            (PlayManager.Instance?.currentBase as CtrHome)?._MyInfo?.SetMyInfo();
            base.Close();
        }
    }
}