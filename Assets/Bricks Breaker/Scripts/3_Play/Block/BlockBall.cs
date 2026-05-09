using UnityEngine;
using DG.Tweening;

public class BlockBall : BlockBase
{
    [Header("Particle Effects")]
    public ParticleSystem fxLoop;
    public ParticleSystem fxGet;

    private void OnEnable()
    {
        gameObject.tag = "Block";
        Reset();
    }

    public override void Reset() { }

    public override void SetData(int health)
    {
        GetComponent<CircleCollider2D>().enabled = true;
        transform.DOLocalMoveY(0f, 0f);
        
        if (fxLoop != null)
            fxLoop.gameObject.SetActive(true);
            
        base.SetData(health);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDestory) return;

        if (collision.CompareTag("Ball"))
        {
#if UNITY_IOS
            if (PlayManager.Instance.isHaptic)
            {
                // iOS Haptic feedback
            }
#endif

            blockGroup?.blockBases.Remove(this);
            CtrBlock.Instance?.CheckAllClear();
            
            fxGet?.Play();

            GetComponent<CircleCollider2D>().enabled = false;
            PoolManager.Despawn(PoolManager.Spawn(CtrPool.Instance.pFxBallGet, transform.position, Quaternion.identity), 1f);
            
            if (fxLoop != null)
                fxLoop.gameObject.SetActive(false);
                
            SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_addball);
            
            Player.Instance?.addBallBlock.Add(this);
            
            transform.SetParent(CtrGame.Instance.transform);
            float value = (transform.position.y - Player.Instance.nextPosition.y) * 0.1f;
            transform.DOMoveY(-4.213f, value).SetEase(Ease.InCubic);
        }
    }
}