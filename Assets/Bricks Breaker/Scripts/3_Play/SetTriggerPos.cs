using UnityEngine;
using DG.Tweening;

public class SetTriggerPos : MonoBehaviour
{
    public enum TriggerType
    {
        Left,
        Right,
        Top,
        Bot
    }

    public TriggerType triggerType;

    private void Start()
    {
        if (Player.Instance == null || Player.Instance.balls == null || Player.Instance.balls.Length == 0)
            return;

        Ball ball = Player.Instance.balls[0]?.GetComponent<Ball>();
        if (ball == null) return;

        float distance = ball.GetComponent<CircleCollider2D>().radius;

        switch (triggerType)
        {
            case TriggerType.Left:
                transform.DOMoveX(distance, 0f).SetRelative(true);
                break;
            case TriggerType.Right:
                transform.DOMoveX(-distance, 0f).SetRelative(true);
                break;
            case TriggerType.Top:
                transform.DOMoveY(-distance, 0f).SetRelative(true);
                break;
            case TriggerType.Bot:
                transform.DOMoveY(distance, 0f).SetRelative(true);
                break;
        }
    }
}