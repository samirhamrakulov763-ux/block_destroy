using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class PopupPause : MonoBehaviour
{
    [Header("UI Elements")]
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI textBest;
    public Switch buttonSwitch;
    public TextMeshProUGUI textMusic;
    public Image imageArrowR;
    public Image imageArrowL;
    public CanvasGroup musicGroup;
    public Image soundButton;
    public Sprite[] spriteSoundButton;

    public bool isOn;

    private readonly float animationDuration = 0.15f;
    private int musicCount = 1;

    public void UIReset()
    {
        if (canvasGroup != null)
            canvasGroup.DOFade(0f, 0f).SetUpdate(true);

#if UNITY_ANDROID
        if (buttonSwitch?.transform.parent != null)
            buttonSwitch.transform.parent.gameObject.SetActive(false);
#else
        buttonSwitch?.SetSwitch();
#endif
    }

    public void Open()
    {
        if (isOn) return;
        isOn = true;
        Time.timeScale = 0;

        if (textBest != null)
            textBest.text = Utility.ChangeThousandsSeparator(GameData.BestScore);

        gameObject.SetActive(true);

        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(1f, animationDuration).SetEase(Ease.OutCubic).SetUpdate(true);
        }

        if (textMusic != null)
            textMusic.text = $"Music {GameData.BgmCount + 1}";
    }

    public void Close()
    {
        if (!isOn) return;
        isOn = false;

        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        Time.timeScale = 1;

        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(0f, animationDuration).SetEase(Ease.OutCubic).SetUpdate(true).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
    }

    public void Click_Home()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        PlayManager.Instance?.LoadScene(Data.scene_home);
    }

    public void Click_Again()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        PlayManager.Instance?.LoadScene(Data.scene_play);
        SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_in);
    }

    public void Click_Music_Left_Arrow()
    {
        GameData.BgmCount = (GameData.BgmCount - 1 + 10) % 10;
        if (textMusic != null)
            textMusic.text = $"Music {GameData.BgmCount + 1}";
    }

    public void Click_Music_Right_Arrow()
    {
        GameData.BgmCount = (GameData.BgmCount + 1) % 10;
        if (textMusic != null)
            textMusic.text = $"Music {GameData.BgmCount + 1}";
    }

    public void SetMusicOnOff(bool value)
    {
        Color color = value ? Utility.HexToColor("dbd5e4") : Utility.HexToColor("3b3253");

        if (textMusic != null)
            textMusic.color = color;
        if (imageArrowR != null)
            imageArrowR.color = color;
        if (imageArrowL != null)
            imageArrowL.color = color;
        if (musicGroup != null)
            musicGroup.blocksRaycasts = value;
    }

    public void SetSoundButton(bool value)
    {
        if (soundButton != null && spriteSoundButton != null && spriteSoundButton.Length >= 2)
        {
            soundButton.sprite = value ? spriteSoundButton[0] : spriteSoundButton[1];
        }
    }
}