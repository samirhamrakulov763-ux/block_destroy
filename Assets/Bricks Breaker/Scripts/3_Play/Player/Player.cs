using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class Player : MonoBehaviour
{
    private static Player _instance;
    public static Player Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<Player>();
            return _instance;
        }
    }

    [Header("Components")]
    public GuideLine guideLine;
    public GameObject[] balls;
    public GameObject selectBall;
    public ParticleSystem fxGet;
    public TextMeshProUGUI textGetBallCount;

    [Header("Settings")]
    [SerializeField] private GameObject center;
    [SerializeField] private float shotDelay = 0.035f;
    [SerializeField] private float moveDuration = 0.15f;

    [HideInInspector] public Vector3 nextPosition;
    [HideInInspector] public List<Ball> activeBall = new List<Ball>();
    [HideInInspector] public List<Ball> inBall = new List<Ball>();
    [HideInInspector] public List<BlockBase> addBallBlock = new List<BlockBase>();
    [HideInInspector] public bool isFirst;
    [HideInInspector] public GameObject shotRot;
    [HideInInspector] public bool isReturnBall;
    [HideInInspector] public int ballMaxCount = 1;
    [HideInInspector] public int ballCount = 1;

    public void SetData()
    {
        selectBall = balls[GameData.SelectBallNum];
        
        SpriteRenderer centerSprite = center?.GetComponent<SpriteRenderer>();
        if (centerSprite != null && selectBall != null)
        {
            Ball ball = selectBall.GetComponent<Ball>();
            if (ball != null && ball.spriteBall != null)
                centerSprite.sprite = ball.spriteBall.sprite;
        }

        PoolManager.CreatePool(selectBall, 50, false, 0);

        shotRot = new GameObject("ShotRot");
        nextPosition = guideLine.transform.position;
        nextPosition.y = transform.position.y;
        
        CtrUI.Instance.SetBallCount(ballCount);
    }

    public void ShotBall()
    {
        CtrUI.Instance.SetReturnBallButton(true);
        isReturnBall = false;
        
        shotRot.transform.position = guideLine.transform.position;
        shotRot.transform.rotation = guideLine.transform.rotation;

        CtrGame.Instance.IsLock = true;

        StartCoroutine(ShotBallCo());
        guideLine.GuidelineOff();
    }

    private IEnumerator ShotBallCo()
    {
        if (center != null)
            center.SetActive(false);

        Vector3 shotPos = guideLine.transform.position;

        for (int i = 0; i < ballMaxCount; i++)
        {
            CtrGame.Instance.ShotSound();

            Ball ball = PoolManager.Spawn(selectBall, shotPos, Quaternion.identity).GetComponent<Ball>();
            ballCount--;
            CtrUI.Instance.SetBallCount(ballCount);

            if (i == 0)
                ball.isFirst = true;

            activeBall.Add(ball);
            ball.SetData(1);

            yield return new WaitForSeconds(shotDelay);

            if (ballCount < 0)
                ballCount = 0;
        }

        yield return new WaitForSeconds(shotDelay);
        
        if (CtrUI.Instance.textBallCount != null)
            CtrUI.Instance.textBallCount.DOFade(0f, 0.1f).SetEase(Ease.OutCubic);
            
        StartCoroutine(CheckTurnCo());
    }

    private IEnumerator CheckTurnCo()
    {
        while (activeBall.Count > 0)
        {
            yield return null;
        }

        StartCoroutine(ReadyPlayerCo());
    }

    public void SetNextPositionX(float posX)
    {
        nextPosition.x = posX;
        
        if (guideLine != null)
        {
            guideLine.transform.DOMoveX(posX, 0f);
            guideLine.transform.rotation = Quaternion.identity;
        }

        if (center != null)
            center.SetActive(true);

        SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_ball_comback);
    }

    private IEnumerator ReadyPlayerCo()
    {
        CtrUI.Instance.SetReturnBallButton(false);
        SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_ball_comback);

        if (CtrUI.Instance.textBallCount != null)
        {
            CtrUI.Instance.textBallCount.DOFade(1f, 0.1f).SetEase(Ease.OutCubic);
            CtrUI.Instance.textBallCount.transform.DOMoveX(nextPosition.x, 0f);
        }

        ballCount = ballMaxCount;
        CtrUI.Instance.SetBallCount(ballMaxCount);

        // Animate additional balls
        for (int i = 0; i < addBallBlock.Count; i++)
        {
            if (addBallBlock[i] != null)
            {
                addBallBlock[i].transform.DOKill();
                addBallBlock[i].transform.DOMove(nextPosition, 0.1f);
                SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_ball_comback);
                fxGet?.Play();
            }
        }

        yield return new WaitForSeconds(0.15f);

        if (addBallBlock.Count > 0 && textGetBallCount != null)
        {
            textGetBallCount.text = $"+{addBallBlock.Count}";
            textGetBallCount.transform.DOMove(nextPosition, 0f);
            textGetBallCount.DOFade(1f, 0f);
            textGetBallCount.transform.DOMoveY(0.5f, 0.2f).SetEase(Ease.OutCubic).SetRelative(true);
            textGetBallCount.DOFade(0f, 1f).SetEase(Ease.Linear).SetDelay(0.2f);
        }

        // Destroy additional ball blocks
        for (int i = 0; i < addBallBlock.Count; i++)
        {
            addBallBlock[i]?.Destory();
        }

        ballMaxCount += addBallBlock.Count;
        ballCount = ballMaxCount;
        CtrUI.Instance.SetBallCount(ballMaxCount);

        addBallBlock.Clear();
        inBall.Clear();
        isFirst = false;

        CtrGame.Instance.NextTurn();
    }

    public void ContinuePlayer()
    {
        StartCoroutine(ContinuePlayerCo());
    }

    private IEnumerator ContinuePlayerCo()
    {
        CtrUI.Instance.SetReturnBallButton(false);
        
        if (CtrUI.Instance.textBallCount != null)
            CtrUI.Instance.textBallCount.DOFade(1f, 0.1f).SetEase(Ease.OutCubic);

        ballMaxCount += 6;
        ballCount = ballMaxCount;
        CtrUI.Instance.SetBallCount(ballMaxCount);

        for (int i = 0; i < addBallBlock.Count; i++)
        {
            if (addBallBlock[i] != null)
            {
                addBallBlock[i].transform.DOKill();
                addBallBlock[i].transform.DOMove(nextPosition, 0.15f);
                fxGet?.Play();
            }
        }

        yield return new WaitForSeconds(0.15f);

        if (addBallBlock.Count > 0 && textGetBallCount != null)
        {
            textGetBallCount.text = $"+{addBallBlock.Count}";
            textGetBallCount.transform.DOMove(nextPosition, 0f);
            textGetBallCount.DOFade(1f, 0f);
            textGetBallCount.transform.DOMoveY(0.5f, 0.2f).SetEase(Ease.OutCubic).SetRelative(true);
            textGetBallCount.DOFade(0f, 1f).SetEase(Ease.Linear).SetDelay(0.2f);
        }

        for (int i = 0; i < addBallBlock.Count; i++)
        {
            addBallBlock[i]?.Destory();
        }

        ballMaxCount += addBallBlock.Count;
        ballCount = ballMaxCount;
        CtrUI.Instance.SetBallCount(ballMaxCount);

        addBallBlock.Clear();
        inBall.Clear();
        isFirst = false;

        CtrGame.Instance.isGameOver = false;
        CtrGame.Instance.NextTurnMoveEnd();
    }

    public void ReturnBall()
    {
        StopAllCoroutines();
        CtrUI.Instance.SetReturnBallButton(false);
        StartCoroutine(ReturnBallCo());
    }

    private IEnumerator ReturnBallCo()
    {
        for (int i = 0; i < activeBall.Count; i++)
        {
            activeBall[i]?.ReturnBall();
        }

        yield return new WaitForSeconds(0.25f);
        activeBall.Clear();
        SetNextPositionX(nextPosition.x);

        StartCoroutine(ReadyPlayerCo());
    }
}