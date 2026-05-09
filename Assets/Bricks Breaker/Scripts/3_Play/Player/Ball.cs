using UnityEngine;
using DG.Tweening;

public class Ball : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteBall;
    
    [HideInInspector] public bool isFirst;
    [HideInInspector] public int damage = 1;

    private float speed = 1f;
    private bool isReset;
    private bool isDestroyOn;

    private void Awake()
    {
        gameObject.tag = "Ball";
        Physics2D.IgnoreLayerCollision(gameObject.layer, gameObject.layer, true);
    }

    public void SetData(int damageValue)
    {
        damage = damageValue;
        isReset = false;
        isDestroyOn = false;

        transform.position = Player.Instance.shotRot.transform.position;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        GetComponent<CircleCollider2D>().enabled = true;
        rb.AddRelativeForce(Player.Instance.shotRot.transform.up.normalized * speed, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Block"))
        {
            CtrGame.Instance.ShotSound();
            isDestroyOn = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("InTrigger"))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            GetComponent<CircleCollider2D>().enabled = false;

            if (!Player.Instance.isFirst)
            {
                Player.Instance.isFirst = true;
                Player.Instance.SetNextPositionX(transform.position.x);
                Reset();
            }
            else
            {
                MoveBall();
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("InTrigger"))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            GetComponent<CircleCollider2D>().enabled = false;

            if (!Player.Instance.isFirst)
            {
                Player.Instance.isFirst = true;
                Player.Instance.SetNextPositionX(transform.position.x);
                Reset();
            }
            else
            {
                MoveBall();
            }
        }
    }

    private void MoveBall()
    {
        GetComponent<CircleCollider2D>().enabled = false;
        rb.linearVelocity = Vector3.zero;
        
        transform.DOKill();
        transform.DOMove(Player.Instance.nextPosition, 0.15f).SetEase(Ease.OutCubic).OnComplete(Reset);
    }

    public void ReturnBall()
    {
        rb.linearVelocity = Vector3.zero;
        GetComponent<CircleCollider2D>().enabled = false;
        
        transform.DOKill();
        transform.DOMove(Player.Instance.nextPosition, 0.25f).SetEase(Ease.OutCubic).OnComplete(Reset);
    }

    private void Reset()
    {
        if (!isReset)
        {
            isReset = true;
            isFirst = false;
            isDestroyOn = false;

            Player.Instance?.activeBall.Remove(this);
            PoolManager.Despawn(gameObject);
        }
    }
}