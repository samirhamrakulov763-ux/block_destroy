using UnityEngine;
using DG.Tweening;

public class ComboEffect : MonoBehaviour
{
    [Header("Sprites")]
    public SpriteRenderer imageCombo;
    public SpriteRenderer imageCombo_overay;

    public void SetCombo()
    {
        int count = CtrGame.Instance.comboCount;
        
        if (CtrUI.Instance != null && CtrUI.Instance.spriteCombo != null && count - 1 < CtrUI.Instance.spriteCombo.Length)
        {
            Sprite sprite = CtrUI.Instance.spriteCombo[count - 1];

            if (imageCombo != null)
                imageCombo.sprite = sprite;
            if (imageCombo_overay != null)
                imageCombo_overay.sprite = sprite;
        }

        if (count == 10)
            CtrUI.Instance?.LuckyBonus();

        // Play sound based on combo count
        if (count <= 1)
            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_block1_destory);
        else if (count <= 3)
            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_block2_destory);
        else if (count <= 5)
            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_block3_destory);
        else if (count <= 7)
            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_block4_destory);
        else if (count <= 9)
            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_block5_destory);
        else
            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_block6_dsstory);

        AnimateCombo(count);
    }

    private void AnimateCombo(int count)
    {
        if (imageCombo != null)
        {
            imageCombo.DOKill();
            imageCombo.transform.DOScale(count + 0.5f, 0f);
            imageCombo.transform.DOScale(1f, 0.15f).SetEase(Ease.OutBounce);
            imageCombo.DOFade(1f, 0f);
            imageCombo.DOFade(0f, 1f).SetDelay(0.15f).OnComplete(() => PoolManager.Despawn(gameObject));
        }

        if (imageCombo_overay != null)
        {
            imageCombo_overay.DOKill();
            imageCombo_overay.DOFade(1f, 0f);
            imageCombo_overay.DOFade(0f, 1f).SetEase(Ease.Linear);
        }

        CtrGame.Instance?.tiltCamera?.Shaking(count * 0.02f);
        CtrGame.Instance.turnScore += count * 10;
    }
}