using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class PanelShop : PanelBase
{
    private static PanelShop _instance;
    public static PanelShop Instance => _instance;

    [Header("Free Items")]
    [SerializeField] private CanvasGroup[] freeList;
    [SerializeField] private TextMeshProUGUI textAds_Cost;
    private readonly int freeGemValue = 3;
    private readonly int freeCoinValue = 19;

    [Header("Gem Shop")]
    [SerializeField] private TextMeshProUGUI[] textGemValue;
    [SerializeField] private Transform[] listTransformGem;
    private readonly int[] buyGemValue = { 30, 80, 170, 360, 950, 2000 };
    private readonly string[] gemProductIds = 
    {
        "gem__30", "gem__80", "gem_170", "gem_360", "gem_950", "gem_2000"
    };

    [Header("Coin Shop")]
    [SerializeField] private TextMeshProUGUI[] textCoinValue;
    [SerializeField] private TextMeshProUGUI[] textCoinCost;
    [SerializeField] private Transform[] listTransformCoin;
    private readonly int[] buyCoinValue = { 150, 400, 1200 };
    private readonly int[] buyCoinCost = { 20, 50, 140 };

    private bool isClick;

    private void Awake()
    {
        if (_instance == null)
            _instance = this;
    }

    public override void Open()
    {
        SetFreeButton();

        for (int i = 0; i < textCoinValue.Length; i++)
        {
            textCoinValue[i].text = Utility.ChangeThousandsSeparator(buyCoinValue[i]);
            textCoinCost[i].text = Utility.ChangeThousandsSeparator(buyCoinCost[i]);
        }

        for (int i = 0; i < buyGemValue.Length; i++)
        {
            textGemValue[i].text = Utility.ChangeThousandsSeparator(buyGemValue[i]);
        }

        base.Open();
    }

    public void Click_Free(int type)
    {
        if (isClick) return;
        isClick = true;

        int rewardValue = type == 0 ? freeGemValue : freeCoinValue;

        ADManager.Instance?.ShowRewardedAd((reward) =>
        {
            if (reward != null)
            {
                if (type == 0)
                {
                    PlayManager.Instance?.commonUI?._GetItem?.GetGem(rewardValue, freeList[0].transform.position);
                    GameData.Gem += rewardValue;
                }
                else
                {
                    PlayManager.Instance?.commonUI?._GetItem?.GetCoin(rewardValue, freeList[1].transform.position);
                    GameData.Coin += rewardValue;
                }
                PlayManager.Instance?.commonUI?.SetToast("Reward received!", 2f);
            }
            else
            {
                PlayManager.Instance?.commonUI?.SetToast("Ad failed, try again", 2f);
            }

            isClick = false;
            SetFreeButton();
        });
    }

    public void Click_BuyGem(int id)
    {
        if (id < 0 || id >= buyGemValue.Length || isClick) return;

        isClick = true;

        PlayManager.Instance?.commonUI?.SetToast($"Buying {buyGemValue[id]} Gems...", 1f);

        switch (id)
        {
            case 0: IAPManager.Instance?.BuyGem30(); break;
            case 1: IAPManager.Instance?.BuyGem80(); break;
            case 2: IAPManager.Instance?.BuyGem170(); break;
            case 3: IAPManager.Instance?.BuyGem360(); break;
            case 4: IAPManager.Instance?.BuyGem950(); break;
            case 5: IAPManager.Instance?.BuyGem2000(); break;
            default: isClick = false; break;
        }

        StartCoroutine(ResetClickAfterDelay(5f));
    }

    private IEnumerator ResetClickAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isClick = false;
    }

    public void ShowGetEffect(string productId)
    {
        int gemAmount = 0;
        int index = -1;

        for (int i = 0; i < gemProductIds.Length; i++)
        {
            if (gemProductIds[i] == productId)
            {
                gemAmount = buyGemValue[i];
                index = i;
                break;
            }
        }

        if (index >= 0 && index < listTransformGem.Length)
        {
            PlayManager.Instance?.commonUI?._GetItem?.GetGem(gemAmount, listTransformGem[index].position);
        }

        PlayManager.Instance?.commonUI?._CoinGem?.SetGem();
        isClick = false;
    }

    public void OnPurchaseFailed(string productId, string reason)
    {
        string message = reason.Contains("Cancelled") ? "Purchase cancelled" : "Purchase failed";
        PlayManager.Instance?.commonUI?.SetToast(message, 2f);
        isClick = false;
    }

    public void Click_BuyCoin(int id)
    {
        if (GameData.Gem >= buyCoinCost[id])
        {
            var ctrHome = PlayManager.Instance?.currentBase as CtrHome;
            if (ctrHome?._PopupBuy != null)
            {
                ctrHome._PopupBuy.buttonOK.onClick.RemoveAllListeners();
                ctrHome._PopupBuy.buttonOK.onClick.AddListener(() => BuyCoinSuccess(id));
                ctrHome._PopupBuy.SetGem(id, buyCoinValue[id]);
            }
        }
        else
        {
            SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_error);
            PlayManager.Instance?.commonUI?.SetToast("Not enough gems.");
        }
    }

    private void BuyCoinSuccess(int id)
    {
        PlayManager.Instance?.commonUI?._GetItem?.GetCoin(buyCoinValue[id], listTransformCoin[id].position);
        GameData.Gem -= buyCoinCost[id];
        PlayManager.Instance?.commonUI?._CoinGem?.SetGem();
        isClick = false;
    }

    private void SetFreeButton()
    {
        bool isAdReady = ADManager.Instance != null;

        foreach (var free in freeList)
        {
            if (free != null)
            {
                free.DOFade(isAdReady ? 1f : 0.5f, 0f);
                free.blocksRaycasts = isAdReady;
            }
        }
    }
}