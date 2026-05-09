using System.Collections;
using UnityEngine;
using DG.Tweening;
using TMPro;
using Spine.Unity;

public class ComboEffectText : MonoBehaviour
{
    [Header("All Clear")]
    public SkeletonGraphic animAllClear;
    public TextMeshProUGUI textAllClear;

    [Header("Lucky")]
    public SkeletonGraphic animLucky;
    public CanvasGroup imageLucky;
    public ParticleSystem fxShot;

    public bool isAllClear;
    public int allClearCount;

    private bool isLucky;

    public void UIReset()
    {
        if (textAllClear != null && textAllClear.transform.parent != null)
            textAllClear.transform.parent.transform.DOScale(0f, 0f);
        if (imageLucky != null)
            imageLucky.transform.DOScale(0f, 0f);
    }

    public void AllClear()
    {
        allClearCount++;
        isAllClear = true;
        gameObject.SetActive(true);

        if (animAllClear != null)
        {
            animAllClear.gameObject.SetActive(true);

            if (CtrGame.Instance.isAllClear)
            {
                if (allClearCount == 2)
                    SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_allclearbonus2);
                else
                    SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_allclearbonus1);

                animAllClear.Skeleton.SetSkin("x2");
            }
            else
            {
                animAllClear.Skeleton.SetSkin("None");
            }

            animAllClear.Skeleton.SetSlotsToSetupPose();
            animAllClear.LateUpdate();
        }

        StartCoroutine(AllClearCo());
    }

    private IEnumerator AllClearCo()
    {
        CtrUI.Instance?.Click_ReturnBall();

        while (isLucky)
            yield return null;

        Vibrate();
        CtrGame.Instance?.tiltCamera?.Shaking(0.1f);

        if (textAllClear != null)
        {
            textAllClear.gameObject.SetActive(true);
            textAllClear.DOFade(1f, 0f);

            int score = CtrGame.Instance.isAllClear ? 200 : 100;
            CtrGame.Instance.turnScore += score;

            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_lucky);

            textAllClear.text = $"+{Utility.ChangeThousandsSeparator(score)}";

            Transform parent = textAllClear.transform.parent;
            if (parent != null)
            {
                parent.transform.DOScale(0f, 0f);
                parent.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
                {
                    if (textAllClear != null)
                        textAllClear.DOFade(0f, 0.25f).SetEase(Ease.OutCubic).SetDelay(1.5f);
                });
            }
        }

        if (animAllClear != null)
            animAllClear.AnimationState.SetAnimation(0, "animation", false);

        yield return new WaitForSeconds(1.8f);

        if (animAllClear != null)
            animAllClear.gameObject.SetActive(false);
        if (textAllClear != null)
        {
            textAllClear.gameObject.SetActive(false);
            textAllClear.DOFade(1f, 0f);
            if (textAllClear.transform.parent != null)
                textAllClear.transform.parent.transform.DOScale(0f, 0f);
        }
    }

    public void Lucky()
    {
        isLucky = true;
        gameObject.SetActive(true);
        
        if (animLucky != null)
            animLucky.gameObject.SetActive(true);
            
        StartCoroutine(LuckyCo());
    }

    private IEnumerator LuckyCo()
    {
        Vibrate();
        yield return null;

        int score = 200;
        CtrGame.Instance.turnScore += score;
        SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_allclearbonus0);

        if (fxShot != null)
            fxShot.Play();
        PlayManager.Instance?.CameraSound();

        if (imageLucky != null)
        {
            imageLucky.DOFade(1f, 0f);
            imageLucky.transform.DOScale(0f, 0f);
            imageLucky.gameObject.SetActive(true);
            imageLucky.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                if (imageLucky != null)
                    imageLucky.DOFade(0f, 0.25f).SetEase(Ease.OutCubic).SetDelay(1.25f);
            });
        }

        if (animLucky != null)
            animLucky.AnimationState.SetAnimation(0, "animation", false);

        yield return new WaitForSeconds(1.5f);
        
        isLucky = false;
        
        if (animLucky != null)
            animLucky.gameObject.SetActive(false);
        if (imageLucky != null)
        {
            imageLucky.gameObject.SetActive(false);
            imageLucky.DOFade(1f, 0f);
        }
    }

    private void Vibrate()
    {
#if UNITY_IOS
        if (PlayManager.Instance.isHaptic)
        {
            // iOS Haptic feedback
        }
#endif
    }
}