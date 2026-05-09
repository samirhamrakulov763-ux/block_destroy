using UnityEngine;
using DG.Tweening;

public class PanelMyPageScrollContent : MonoBehaviour
{
    public CostType costType;
    public int cost;

    private GameObject selectFrame;
    private PanelMyPageScroll panelMyPageScroll;
    private int id;

    public void InIt(PanelMyPageScroll panelMyPageScroll, int id)
    {
        this.id = id;
        this.panelMyPageScroll = panelMyPageScroll;
        selectFrame = transform.GetChild(0).gameObject;
    }

    public void Active(float time = 0.25f)
    {
        transform.DOScale(1f, time).SetEase(Ease.OutQuad);
        transform.SetAsLastSibling();
    }

    public void Deactive(float time = 0.25f)
    {
        transform.DOScale(0.8f, time).SetEase(Ease.OutQuad);
        transform.SetAsFirstSibling();
    }

    public void Select()
    {
        panelMyPageScroll.selectIcon?.Deselect();
        panelMyPageScroll.selectIcon?.Deactive();

        panelMyPageScroll.selectIcon = this;
        selectFrame.SetActive(panelMyPageScroll.isOn);
        GameData.Select_Icon = id;

        panelMyPageScroll.SetButtons();
        Active();
    }

    public void Deselect()
    {
        selectFrame.SetActive(false);
    }

    public void OffSelectFrame()
    {
        selectFrame.SetActive(false);
    }

    public void OnSelectFrame()
    {
        selectFrame.SetActive(true);
    }

    public void BuyItem()
    {
        var ctrHome = PlayManager.Instance?.currentBase as CtrHome;

        switch (costType)
        {
            case CostType.Coin:
                if (GameData.Coin >= cost)
                {
                    ctrHome?._PopupBuy?.buttonOK.onClick.AddListener(BuySuccess);
                    ctrHome?._PopupBuy?.SetIcon(id);
                }
                else
                {
                    PlayManager.Instance?.commonUI?.SetToast("Not enough coins.");
                    SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_error);
                }
                break;

            case CostType.Gem:
                if (GameData.Gem >= cost)
                {
                    ctrHome?._PopupBuy?.buttonOK.onClick.AddListener(BuySuccess);
                    ctrHome?._PopupBuy?.SetIcon(id);
                }
                else
                {
                    PlayManager.Instance?.commonUI?.SetToast("Not enough gems.");
                    SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_error);
                }
                break;
        }
    }

    private void BuySuccess()
    {
        switch (costType)
        {
            case CostType.Coin:
                GameData.Coin -= cost;
                PlayManager.Instance?.commonUI?._CoinGem?.SetCoin();
                panelMyPageScroll.UnlockIconByNum(id);
                panelMyPageScroll.SetButtons();
                break;
            case CostType.Gem:
                GameData.Gem -= cost;
                PlayManager.Instance?.commonUI?._CoinGem?.SetGem();
                panelMyPageScroll.UnlockIconByNum(id);
                panelMyPageScroll.SetButtons();
                break;
        }
    }
}