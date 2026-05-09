using UnityEngine;
using TMPro;
using DG.Tweening;
using System.Text.RegularExpressions;

public class PanelNickName : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField textNickInput;
    public RectTransform myPanel;

    private readonly float animationDuration = 0.25f;
    private readonly int minNameLength = 3;

    public void ClickOK()
    {
        if (textNickInput.text.Length < minNameLength)
        {
            PlayManager.Instance?.commonUI?.SetToast("<color=#404252>Nickname length is short</color>");
            return;
        }

        GameData.NickName = textNickInput.text;
        PlayManager.Instance?.commonUI?.SetToast("Success!!");

        (PlayManager.Instance?.currentBase as CtrHome)?._MyInfo?.SetMyInfo();

        Destroy(gameObject);
    }

    public void ClosePanel()
    {
        Destroy(gameObject);
    }

    public void StartEditing()
    {
        myPanel.DOKill();
        myPanel.DOAnchorPosY(150f, animationDuration).SetEase(Ease.InOutFlash);
    }

    public void ValueChanged()
    {
        string text = textNickInput.text;
        textNickInput.text = Regex.Replace(text, @"[^0-9a-zA-Z]", "", RegexOptions.Singleline);
    }

    public void EndEditing()
    {
        string text = textNickInput.text;
        textNickInput.text = Regex.Replace(text, @"[^0-9a-zA-Z]", "", RegexOptions.Singleline);

        myPanel.DOKill();
        myPanel.DOAnchorPosY(0f, animationDuration).SetEase(Ease.InOutFlash);
    }
}