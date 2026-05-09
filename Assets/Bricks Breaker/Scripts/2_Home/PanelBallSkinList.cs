using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanelBallSkinList : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject[] costIcon;
    public TextMeshProUGUI textCost;
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textAdsFree;
    public GameObject selected;
    public GameObject select;
    public GameObject objCost;
    public GameObject objAds;
    public Image imageBall;
    public Image sliderAds;

    [HideInInspector] public BallSkinData ballSkinData;

    private bool isSelect;
    private int adsValue;
    private const int ADS_REQUIRED = 3;

    public void SetList()
    {
        InitializeUI();
        SetupButton();
        SetupBallData();
        UpdateUnlockState();
    }

    private void InitializeUI()
    {
        selected.SetActive(false);
        select.SetActive(false);
        objCost.SetActive(false);
        objAds.SetActive(false);
    }

    private void SetupButton()
    {
        GetComponent<Button>().onClick.RemoveAllListeners();
        GetComponent<Button>().onClick.AddListener(Click_List);
    }

    private void SetupBallData()
    {
        textName.text = ballSkinData.ballName;
        textCost.text = Utility.ChangeThousandsSeparator(ballSkinData.cost);

        // Check unlock status
        ballSkinData.isUnlock = ballSkinData.id == 0 || 
            PlayerPrefs2.GetBool($"ball {ballSkinData.id}");

        // Set ball image
        var homeBase = PlayManager.Instance?.currentBase as CtrHome;
        if (homeBase?.panelBallSkin != null)
        {
            imageBall.sprite = homeBase.panelBallSkin.GetBallSprite($"skin_{ballSkinData.ballName}");
            imageBall.SetNativeSize();
        }
    }

    private void UpdateUnlockState()
    {
        if (ballSkinData.isUnlock)
        {
            select.SetActive(true);
        }
        else
        {
            foreach (var icon in costIcon)
                icon.SetActive(false);

            switch (ballSkinData.costType)
            {
                case CostType.Coin:
                    costIcon[0].SetActive(true);
                    objCost.SetActive(true);
                    break;
                case CostType.Gem:
                    costIcon[1].SetActive(true);
                    objCost.SetActive(true);
                    break;
                case CostType.Ads:
                    adsValue = PlayerPrefs.GetInt($"ball ads {ballSkinData.id}", ADS_REQUIRED);
                    sliderAds.fillAmount = (float)adsValue / ADS_REQUIRED;
                    textAdsFree.text = $"FREE\n<color=#ffffff><size=20>{adsValue}/3</size></color>";
                    objAds.SetActive(true);
                    break;
            }
        }
    }

    public void UnSelect()
    {
        if (!isSelect) return;
        isSelect = false;
        selected.SetActive(false);
        select.SetActive(true);
    }

    public void Select()
    {
        if (isSelect) return;
        isSelect = true;

        var homeBase = PlayManager.Instance?.currentBase as CtrHome;
        if (homeBase?.panelBallSkin != null)
        {
            homeBase.panelBallSkin.selectSkinList?.UnSelect();
            homeBase.panelBallSkin.selectSkinList = this;
        }

        selected.SetActive(true);
        select.SetActive(false);
    }

    public void Click_List()
    {
        if (ballSkinData.isUnlock)
        {
            Select();
            GameData.SelectBallNum = ballSkinData.id;
            SoundManager.Instance?.PlayEffect(SoundList.sound_skin_btn_equip);
        }
        else
        {
            Buy();
        }
    }

    private void Buy()
    {
        var homeBase = PlayManager.Instance?.currentBase as CtrHome;
        if (homeBase == null) return;

        switch (ballSkinData.costType)
        {
            case CostType.Coin:
                if (GameData.Coin >= ballSkinData.cost)
                {
                    homeBase._PopupBuy.buttonOK.onClick.RemoveAllListeners();
                    homeBase._PopupBuy.buttonOK.onClick.AddListener(BuySuccess);
                    homeBase._PopupBuy.SetBallIcon(imageBall.sprite);
                }
                else
                {
                    PlayManager.Instance?.commonUI?.SetToast("Not enough coins.");
                    SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_error);
                }
                break;

            case CostType.Gem:
                if (GameData.Gem >= ballSkinData.cost)
                {
                    homeBase._PopupBuy.buttonOK.onClick.RemoveAllListeners();
                    homeBase._PopupBuy.buttonOK.onClick.AddListener(BuySuccess);
                    homeBase._PopupBuy.SetBallIcon(imageBall.sprite);
                }
                else
                {
                    PlayManager.Instance?.commonUI?.SetToast("Not enough gems.");
                    SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_error);
                }
                break;

            case CostType.Ads:
                ADManager.Instance?.ShowRewardedAd((reward) =>
                {
                    if (reward != null)
                    {
                        adsValue--;
                        if (adsValue <= 0)
                        {
                            BallUnlockByID();
                            SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_get_skinmp3);
                            PlayManager.Instance?.commonUI?.SetToast("Skin unlocked!", 2f);
                        }
                        else
                        {
                            PlayerPrefs.SetInt($"ball ads {ballSkinData.id}", adsValue);
                            PlayManager.Instance?.commonUI?.SetToast($"Watch {adsValue} more ads to unlock", 2f);
                        }
                        SetList();
                    }
                    else
                    {
                        PlayManager.Instance?.commonUI?.SetToast("Ad failed, try again", 2f);
                    }
                });
                break;
        }
    }

    public void BuySuccess()
    {
        switch (ballSkinData.costType)
        {
            case CostType.Coin:
                GameData.Coin -= ballSkinData.cost;
                PlayManager.Instance?.commonUI?._CoinGem?.SetCoin();
                break;
            case CostType.Gem:
                GameData.Gem -= ballSkinData.cost;
                PlayManager.Instance?.commonUI?._CoinGem?.SetGem();
                break;
        }

        SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_get_skinmp3);
        BallUnlockByID();
        SetList();
        
        Select();
        GameData.SelectBallNum = ballSkinData.id;
    }

    private void BallUnlockByID()
    {
        PlayerPrefs2.SetBool($"ball {ballSkinData.id}", true);
        ballSkinData.isUnlock = true;
    }
}