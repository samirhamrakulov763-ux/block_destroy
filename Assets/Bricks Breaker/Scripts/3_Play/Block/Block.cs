using UnityEngine;
using DG.Tweening;

public class Block : BlockBase
{
    [Header("Block Components")]
    public SpriteRenderer shadow;
    public ParticleSystem fxHit;

    private void OnEnable()
    {
        gameObject.tag = "Block";
        Reset();
    }

    public override void Reset()
    {
        shadow?.DOKill();
        shadow?.DOFade(0f, 0f);
        
        mySprite?.DOKill();
        mySprite?.DOFade(0f, 0f);
        mySprite?.transform.DOKill();
        mySprite?.transform.DOScale(1f, 0f);

        transform.DOKill();
        transform.DOLocalMoveY(0.3f, 0f);
    }

    public override void SetData(int health)
    {
        isDestory = false;
        blockHealth = health;
        
        // Устанавливаем спрайт в зависимости от здоровья
        UpdateSpriteByHealth();
        
        // Устанавливаем текст здоровья
        if (textHealht != null)
        {
            textHealht.text = Utility.ChangeThousandsSeparator(health);
        }
        
        InAnimation();
    }

    /// <summary>
    /// Циклическая система: 28 → 27 → ... → 0 → 28 → ...
    /// </summary>
    private int GetSpriteIndexByHealth(int health)
    {
        if (health <= 0) return 0;
        
        // Циклический индекс от 0 до 28
        int cycleIndex = (health - 1) % 29;
        
        // Инвертируем, чтобы большие значения давали большие индексы
        // 1-4 → 0, 5-8 → 1, ... 113-116 → 28
        return cycleIndex;
    }

    private void UpdateSpriteByHealth()
    {
        if (mySprite == null || CtrBlock.Instance == null) return;
        
        int spriteIndex = GetSpriteIndexByHealth(blockHealth);
        
        // Проверяем границы массива
        if (spriteIndex >= 0 && spriteIndex < CtrBlock.Instance.blockSprites.Length)
        {
            mySprite.sprite = CtrBlock.Instance.blockSprites[spriteIndex];
        }
        else
        {
            Debug.LogWarning($"Sprite index {spriteIndex} out of range! Health: {blockHealth}, Length: {CtrBlock.Instance.blockSprites.Length}");
            // Fallback to last sprite
            if (CtrBlock.Instance.blockSprites.Length > 0)
                mySprite.sprite = CtrBlock.Instance.blockSprites[CtrBlock.Instance.blockSprites.Length - 1];
        }
    }

    private void InAnimation()
    {
        shadow?.DOFade(1f, 0.2f).SetEase(Ease.OutCubic);
        mySprite?.DOFade(1f, 0.2f).SetEase(Ease.OutCubic);
        transform.DOLocalMoveY(0f, 0.2f).SetEase(Ease.OutCubic);
    }

    public override void InDamage(Collision2D collision)
    {
        HitFx();

        Ball ball = collision.gameObject.GetComponent<Ball>();
        if (ball != null)
        {
            blockHealth -= ball.damage;
            if (textHealht != null)
                textHealht.text = Utility.ChangeThousandsSeparator(blockHealth);
        }

        // Обновляем спрайт после получения урона
        UpdateSpriteByHealth();

        if (blockHealth <= 0)
        {
            if (CtrGame.Instance.comboCount < 10)
                CtrGame.Instance.comboCount++;

            ComboEffect comboEffect = PoolManager.Spawn(CtrPool.Instance.pComboEffect, transform.position, Quaternion.identity)
                .GetComponent<ComboEffect>();
            comboEffect?.SetCombo();

            blockHealth = 0;
            Destory();
            CtrBlock.Instance?.CheckAllClear();
        }
    }

    public override void Destory()
    {
        if (isDestory) return;
        isDestory = true;

        if (!isBall)
        {
            PoolManager.Despawn(PoolManager.Spawn(CtrPool.Instance.pFxBlockBoom, transform.position, Quaternion.identity), 1f);
            PlayManager.Instance.countBreakeBrick++;

#if UNITY_IOS
            if (PlayManager.Instance.isHaptic)
            {
                // iOS Haptic feedback
                UnityEngine.iOS.Device.Vibrate();
            }
#endif
        }

        Reset();
        blockGroup?.blockBases.Remove(this);
        PoolManager.Despawn(gameObject);
    }

    public override void HitFx()
    {
        if (textHealht != null)
        {
            textHealht.transform.DOKill();
            textHealht.transform.DOScale(0.1f, 0f);
            textHealht.transform.DOScale(0.125f, 0.05f).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                if (textHealht != null)
                    textHealht.transform.DOScale(0.1f, 0.05f).SetEase(Ease.OutCubic);
            });
        }

        fxHit?.Play();

        if (mySprite != null)
        {
            mySprite.DOKill();
            mySprite.transform.DOScale(0.95f, 0.1f).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                if (mySprite != null)
                    mySprite.transform.DOScale(1f, 0.1f).SetEase(Ease.OutCirc);
            });
        }
    }
}