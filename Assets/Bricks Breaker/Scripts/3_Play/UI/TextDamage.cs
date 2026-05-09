using UnityEngine;
using DG.Tweening;
using TMPro;

public class TextDamage : MonoBehaviour
{
    private TextMeshProUGUI textDamage;
    private TextMeshProUGUI textDamageCri;
    private TextMeshProUGUI textDamageMagic;
    private CanvasGroup canvasGroup;

    private readonly float moveDistance = 55f;
    private readonly float fadeDelay = 0.5f;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        textDamage = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        textDamageCri = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        textDamageMagic = transform.GetChild(2).GetComponent<TextMeshProUGUI>();
    }

    private void Reset()
    {
        if (textDamage != null)
            textDamage.gameObject.SetActive(false);
        if (textDamageCri != null)
            textDamageCri.gameObject.SetActive(false);
        if (textDamageMagic != null)
            textDamageMagic.gameObject.SetActive(false);

        gameObject.SetActive(false);
        transform.DOKill();

        if (canvasGroup != null)
        {
            canvasGroup.transform.DOKill();
            canvasGroup.transform.DOScale(0f, 0f);
            canvasGroup.DOFade(1f, 0f);
        }
    }

    public void Damage(int damage, bool isCritical = false, int num = 0)
    {
        Reset();
        gameObject.SetActive(true);

        if (isCritical)
        {
            ShowCriticalDamage(damage);
        }
        else
        {
            ShowNormalDamage(damage, num);
        }
    }

    private void ShowCriticalDamage(int damage)
    {
        if (textDamageCri != null)
        {
            textDamageCri.text = damage.ToString();
            textDamageCri.gameObject.SetActive(true);
        }

        if (canvasGroup != null)
        {
            canvasGroup.transform.DOKill();
            canvasGroup.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
            canvasGroup.DOKill();
            canvasGroup.DOFade(0, 0.15f).SetEase(Ease.Linear).SetDelay(fadeDelay).OnComplete(OffTextEffect);
        }

        transform.DOLocalMoveY(moveDistance, 0.15f).SetEase(Ease.OutCubic).SetRelative(true);
    }

    private void ShowNormalDamage(int damage, int num)
    {
        if (num == 0)
        {
            if (textDamage != null)
            {
                textDamage.text = damage.ToString();
                textDamage.gameObject.SetActive(true);
            }
            if (textDamageMagic != null)
                textDamageMagic.gameObject.SetActive(false);
        }
        else
        {
            if (textDamageMagic != null)
            {
                textDamageMagic.text = damage.ToString();
                textDamageMagic.gameObject.SetActive(true);
            }
            if (textDamage != null)
                textDamage.gameObject.SetActive(false);
        }

        if (canvasGroup != null)
        {
            canvasGroup.transform.DOKill();
            canvasGroup.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
            canvasGroup.DOKill();
            canvasGroup.DOFade(0, 0.15f).SetEase(Ease.Linear).SetDelay(fadeDelay).OnComplete(OffTextEffect);
        }

        transform.DOLocalMoveY(moveDistance, 0.15f).SetEase(Ease.OutCubic).SetRelative(true);
    }

    private void OffTextEffect()
    {
        Reset();
        gameObject.SetActive(false);
    }
}