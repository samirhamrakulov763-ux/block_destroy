using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;

public class PanelMyPageScroll : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Settings")]
    public float contentSizeWidth;
    public Transform contentTransform;
    public Transform centerTransform;
    public List<PanelMyPageScrollContent> contents = new List<PanelMyPageScrollContent>();

    [Header("Buttons")]
    public GameObject btnSelect;
    public GameObject btnSelected;
    public GameObject btnBuyCoin;
    public GameObject btnBuyGem;
    public GameObject btnBuyAds;
    public TextMeshProUGUI textCostGem;
    public TextMeshProUGUI textCostCoin;
    public TextMeshProUGUI textAds;

    public PanelMyPageScrollContent selectIcon;
    public bool isOn;
    public int selectNum;

    private bool isAnim;
    private bool isDragging;
    private bool isInteractable;
    private Vector2 firstPos;
    private readonly float dragThreshold = 50f;
    private readonly float moveDuration = 0.25f;

    public void SetData()
    {
        UnlockIconByNum(0);
        selectNum = GameData.Select_Icon;

        for (int i = 0; i < contents.Count; i++)
        {
            contents[i].InIt(this, i);
            contents[i].transform.DOLocalMoveX(contentSizeWidth * i, 0f);
            contents[i].Deactive(0f);
        }

        contentTransform.DOLocalMoveX(-(contentSizeWidth * selectNum), 0f);
        contents[selectNum].Active(0f);
        SetButtons();
        contents[selectNum].Select();
    }

    public void OnScroll()
    {
        isOn = true;
        centerTransform.DOScale(1f, 0.15f).SetEase(Ease.OutSine);

        foreach (var content in contents)
        {
            content.gameObject.SetActive(true);
        }

        selectIcon?.OnSelectFrame();
        SetButtons();
    }

    public void OffScroll()
    {
        isOn = false;
        selectNum = GameData.Select_Icon;
        centerTransform.DOScale(0.85f, 0.15f).SetEase(Ease.OutSine);

        for (int i = 0; i < contents.Count; i++)
        {
            if (selectNum != i)
            {
                contents[i].gameObject.SetActive(false);
            }
            contents[i].Deactive();
        }

        selectIcon?.OffSelectFrame();

        (PlayManager.Instance?.currentBase as CtrHome)?.panelMyPage.SetInfoGroup(true);
        contents[selectNum].Active();
        SetMoveX();
    }

    public void UnlockIconByNum(int id)
    {
        PlayerPrefs2.SetBool($"Icon_Unlock{id}", true);
    }

    public void SetMoveX()
    {
        contentTransform.DOLocalMoveX(-(contentSizeWidth * selectNum), 0f);
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (!isOn || isAnim) return;
        isInteractable = false;
        firstPos = data.position;
    }

    public void OnDrag(PointerEventData data)
    {
        if (!isOn || isDragging) return;
        isInteractable = true;

        float deltaX = firstPos.x - data.position.x;

        if (deltaX > dragThreshold && selectNum < contents.Count - 1)
        {
            StartDrag(true);
        }
        else if (deltaX < -dragThreshold && selectNum > 0)
        {
            StartDrag(false);
        }
    }

    private void StartDrag(bool moveNext)
    {
        isDragging = true;
        isAnim = true;

        SoundManager.Instance?.PlayEffect(SoundList.sound_common_sfx_swipe);

        contentTransform.DOLocalMoveX((moveNext ? -contentSizeWidth : contentSizeWidth), moveDuration)
            .SetEase(Ease.OutFlash).SetRelative(true).OnComplete(() =>
            {
                isDragging = false;
                isInteractable = false;
            });

        contents[selectNum].Deactive();
        selectNum += moveNext ? 1 : -1;
        contents[selectNum].Active();

        SetButtons();
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (!isOn) return;
        isAnim = false;
    }

    public void SetButtons()
    {
        if (PlayerPrefs2.GetBool($"Icon_Unlock{selectNum}"))
        {
            btnBuyCoin.SetActive(false);
            btnBuyGem.SetActive(false);

            if (selectNum == GameData.Select_Icon)
            {
                btnSelected.SetActive(true);
                btnSelect.SetActive(false);
            }
            else
            {
                btnSelected.SetActive(false);
                btnSelect.SetActive(true);
            }
        }
        else
        {
            btnSelected.SetActive(false);
            btnSelect.SetActive(false);
            
            int cost = contents[selectNum].cost;

            switch (contents[selectNum].costType)
            {
                case CostType.Coin:
                    btnBuyCoin.SetActive(true);
                    btnBuyGem.SetActive(false);
                    btnBuyAds.SetActive(false);
                    textCostCoin.text = Utility.ChangeThousandsSeparator(cost);
                    break;
                case CostType.Gem:
                    btnBuyCoin.SetActive(false);
                    btnBuyGem.SetActive(true);
                    btnBuyAds.SetActive(false);
                    textCostGem.text = Utility.ChangeThousandsSeparator(cost);
                    break;
                case CostType.Ads:
                    btnBuyCoin.SetActive(false);
                    btnBuyGem.SetActive(false);
                    btnBuyAds.SetActive(true);
                    textAds.text = "";
                    break;
            }
        }
    }

    public void Click_Select()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_skin_btn_equip);
        contents[selectNum].Select();
    }

    public void Click_Buy()
    {
        contents[selectNum].BuyItem();
    }
}