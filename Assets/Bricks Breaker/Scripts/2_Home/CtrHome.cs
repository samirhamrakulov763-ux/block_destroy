using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

#if UNITY_IOS
using UnityEngine.iOS;
#endif

public class CtrHome : CtrBase
{
    [Header("UI Settings")]
    public RectTransform panelSetting;
    public Image settingDim;
    public CanvasGroup canvasGroupHome;
    public MyInfo _MyInfo;
    public GameObject lockScreen;

    [Header("Panels")]
    public PanelStart panelStart;
    public PanelMyPage panelMyPage;
    public PanelRanking panelRanking;
    public PanelBallSkin panelBallSkin;
    public PanelShop panelShop;
    public PopupBuy _PopupBuy;

    [Header("IOS Settings")]
    public GameObject settingObjHaptic;

    private bool isOpenSetting;
    private readonly float posOpenY = -10f;
    private readonly float posCloseY = -930f;
    private readonly float animationDuration = 0.2f;

    public void Start()
    {
        SetData();
    }

    private void SetData()
    {
        SetHomeUI(false, null, 0f);

        PlayManager.Instance?.commonUI?._CoinGem?.SetCoin();
        PlayManager.Instance?.commonUI?._CoinGem?.SetGem();

        if (string.IsNullOrEmpty(GameData.NickName))
        {
            Instantiate(Resources.Load("Popup/Popup_InputName"));
        }

        // Reset UI panels
        panelRanking?.UIReset();
        panelStart?.UIReset();
        panelMyPage?.UIReset();
        panelBallSkin?.UIReset();
        panelShop?.UIReset();
        _PopupBuy?.UIReset();

#if UNITY_IOS
        SetupIOSReview();
#else
        if (settingObjHaptic != null)
            settingObjHaptic.SetActive(false);
#endif

        if (!string.IsNullOrEmpty(GameData.NickName))
        {
            SetMyInfoMyPage();
        }
    }

#if UNITY_IOS
    private void SetupIOSReview()
    {
        if (!GameData.ReviewSuccess)
        {
            if (GameData.ReviewCount != 0 && GameData.ReviewCount % 10 == 0)
            {
                GameData.ReviewSuccess = true;
                Device.RequestStoreReview();
            }
            else
            {
                GameData.ReviewCount++;
            }
        }
        else
        {
            if (GameData.ReviewCount != 0 && GameData.ReviewCount % 1000 == 0)
            {
                Device.RequestStoreReview();
            }
            else
            {
                GameData.ReviewCount++;
            }
        }
    }
#endif

    public void SetMyInfoMyPage()
    {
        StartCoroutine(SetMyInfoMyPageCo());
    }

    private IEnumerator SetMyInfoMyPageCo()
    {
        yield return null;

        _MyInfo?.SetMyInfo();
        panelMyPage?.SetMyPage();
        SetHomeUI(true, null);
    }

    public void Click_MyPage()
    {
        PlayManager.Instance?.commonUI?._CoinGem?.Hide();
        panelMyPage?.Open();
    }

    public void ClickPlay()
    {
        panelStart?.SetPanelStart();
    }

    public void Click_Ball()
    {
        if (panelBallSkin != null)
        {
            panelBallSkin.SetData();
            panelBallSkin.Open();
        }
    }

    public void Click_Ranking()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        PlayManager.Instance?.commonUI?._CoinGem?.Hide();
        panelRanking?.ShowPanel();
    }

    public void Click_Settings()
    {
        if (panelSetting == null || settingDim == null || canvasGroupHome == null)
            return;

        if (!isOpenSetting)
        {
            settingDim.gameObject.SetActive(true);
            settingDim.DOFade(1f, animationDuration).SetUpdate(true);

            isOpenSetting = true;
            panelSetting.DOAnchorPosY(posOpenY, animationDuration).SetEase(Ease.InOutCubic).SetUpdate(true);
            SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);

            SetHomeUI(false);
        }
        else
        {
            isOpenSetting = false;
            panelSetting.DOAnchorPosY(posCloseY, animationDuration).SetEase(Ease.OutCubic).SetUpdate(true);
            SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_close);

            settingDim.DOFade(0f, animationDuration).SetUpdate(true).OnComplete(() =>
            {
                if (settingDim != null)
                    settingDim.gameObject.SetActive(false);
            });

            SetHomeUI(true);
        }

        if (lockScreen != null)
            lockScreen.SetActive(isOpenSetting);
    }

    public void Click_Restore()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
    }

    public void Click_Review()
    {
        if (!string.IsNullOrEmpty(Data.url_instagram))
        {
            Application.OpenURL(Data.url_instagram);
            SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        }
    }

    public void Click_OtherGames()
    {
        if (!string.IsNullOrEmpty(Data.url_app))
        {
            Application.OpenURL(Data.url_app);
            SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        }
    }

    public void Click_Facebook()
    {
        if (!string.IsNullOrEmpty(Data.url_facebook))
        {
            Application.OpenURL(Data.url_facebook);
            SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        }
    }

    public void Click_Shop()
    {
        panelShop?.Open();
    }

    public void SetHomeUI(bool value, CanvasGroup targetGroup = null, float t = 0.25f)
    {
        if (canvasGroupHome == null) return;

        if (!value)
        {
            KillTweens(canvasGroupHome);

            canvasGroupHome.DOFade(0f, t).SetEase(Ease.OutSine);
            canvasGroupHome.transform.DOScale(1.15f, t).SetEase(Ease.OutSine).OnComplete(() =>
            {
                if (canvasGroupHome != null)
                    canvasGroupHome.gameObject.SetActive(false);

                if (targetGroup?.gameObject != null)
                {
                    targetGroup.gameObject.SetActive(true);
                    KillTweens(targetGroup);
                    targetGroup.DOFade(1f, t).SetEase(Ease.OutCubic);
                    targetGroup.transform.DOScale(1f, t).SetEase(Ease.OutCubic);

                    if (targetGroup.TryGetComponent(out PanelRanking ranking))
                    {
                        ranking.ShowPanel();
                    }
                }
            });
        }
        else
        {
            PlayManager.Instance?.commonUI?._CoinGem?.Show();

            if (targetGroup?.gameObject != null)
            {
                KillTweens(targetGroup);
                targetGroup.DOFade(0f, t).SetEase(Ease.OutCubic);
                targetGroup.transform.DOScale(0.95f, t).SetEase(Ease.OutCubic).OnComplete(() =>
                {
                    if (targetGroup?.gameObject != null)
                        targetGroup.gameObject.SetActive(false);

                    if (canvasGroupHome?.gameObject != null)
                    {
                        canvasGroupHome.gameObject.SetActive(true);
                        KillTweens(canvasGroupHome);
                        canvasGroupHome.DOFade(1f, t).SetEase(Ease.OutCubic);
                        canvasGroupHome.transform.DOScale(1f, t).SetEase(Ease.OutBack);
                    }
                });
            }
            else if (canvasGroupHome.gameObject != null)
            {
                canvasGroupHome.gameObject.SetActive(true);
                KillTweens(canvasGroupHome);
                canvasGroupHome.DOFade(1f, t).SetEase(Ease.OutCubic);
                canvasGroupHome.transform.DOScale(1f, t).SetEase(Ease.OutBack);
            }
        }
    }

    public void SetHomeUI(bool value)
    {
        if (canvasGroupHome == null) return;

        if (!value)
        {
            KillTweens(canvasGroupHome);
            canvasGroupHome.transform.DOScale(0.9f, 0.25f).SetEase(Ease.OutCubic);
            PlayManager.Instance?.commonUI?._CoinGem?.SetSmallSize();
        }
        else
        {
            KillTweens(canvasGroupHome);
            canvasGroupHome.transform.DOScale(1f, 0.2f).SetEase(Ease.InOutCubic);
            PlayManager.Instance?.commonUI?._CoinGem?.SetLargeSize();
        }
    }

    private void KillTweens(Component comp)
    {
        if (comp == null) return;
        
        comp.transform.DOKill();
        if (comp is CanvasGroup cg)
            cg.DOKill();
    }

    private void OnDestroy()
    {
        DOTween.KillAll();
    }

#if UNITY_ANDROID
    private void Update()
    {
        bool isEscapePressed = false;

#if ENABLE_INPUT_SYSTEM
        isEscapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        isEscapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

        if (isEscapePressed && PlayManager.Instance?.panelBase == null && PlayManager.Instance?.isPopupOn == false)
        {
            Instantiate(Resources.Load("Popup/Popup_Exit"));
        }
    }
#endif
}