using UnityEngine;
using DG.Tweening;
using TMPro;

public class BlockBase : MonoBehaviour
{
    [Header("Components")]
    public SpriteRenderer mySprite;
    public TextMeshPro textHealht;

    [HideInInspector] public BlockGroup blockGroup;
    [HideInInspector] public bool isBall;
    [HideInInspector] public int blockHealth;
    [HideInInspector] public bool isDestory;

    public virtual void SetData(int health)
    {
        isDestory = false;
        
        if (textHealht != null)
        {
            textHealht.text = Utility.ChangeThousandsSeparator(health);
            blockHealth = health;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestory) return;

        if (collision.gameObject.CompareTag("Ball"))
        {
            InDamage(collision);
        }
    }

    public virtual void InDamage(Collision2D collision)
    {
        HitFx();

        Ball ball = collision.gameObject.GetComponent<Ball>();
        if (ball != null)
        {
            blockHealth -= ball.damage;
            if (textHealht != null)
                textHealht.text = Utility.ChangeThousandsSeparator(blockHealth);
        }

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

    public virtual void Destory()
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
            }
#endif
        }

        Reset();
        blockGroup?.blockBases.Remove(this);
        PoolManager.Despawn(gameObject);
    }

    public virtual void Reset() { }
    public virtual void HitFx() { }
}