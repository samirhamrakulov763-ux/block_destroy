using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CtrUI : CtrBase
{
    private static CtrUI _instance;
    public static CtrUI Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<CtrUI>();
            return _instance;
        }
    }

    [Header("UI References")]
    public PopupPause _PopupPause;
    public PopupContinue _PopupContinue;
    public TextMeshProUGUI textBallCount;
    public GameObject btnReturnBall;
    public TextMeshProUGUI textTurn;
    public TextMeshProUGUI textScore;
    public Sprite[] spriteCombo;
    public ComboEffectText _ComboEffectText;
    public SpeedManager speedManager;
    public Camera mainCamera;

    private bool isScoreAnim;
    private bool isLucky;
    private readonly float[] cameraSizes = { 7.8f, 7.6f, 7.4f, 7.2f, 6.4f };

    public void SetTurn(int num)
    {
        if (textTurn != null)
            textTurn.text = num.ToString();
    }

    public void AllClear()
    {
        _ComboEffectText?.AllClear();
        PlayManager.Instance.countAllClear++;
    }

    public void LuckyBonus()
    {
        if (isLucky) return;
        isLucky = true;
        
        _ComboEffectText?.Lucky();
        PlayManager.Instance.countLuckyBonus++;
    }

    public void NextTurnReady()
    {
        isLucky = false;
    }

    private void Awake()
    {
        _PopupPause?.UIReset();
        _PopupContinue?.UIReset();
        _ComboEffectText?.UIReset();

        SetReturnBallButton(false);
        SetResolutionScreen();

        if (speedManager == null)
            speedManager = FindObjectOfType<SpeedManager>();
    }

    public void SetResolutionScreen()
    {
#if UNITY_ANDROID
        float screenRatio = (float)Screen.width / Screen.height;
        
        if (screenRatio < 0.47f)
            mainCamera.orthographicSize = cameraSizes[0]; // 9:19.5
        else if (screenRatio < 0.48f)
            mainCamera.orthographicSize = cameraSizes[1]; // 9:19
        else if (screenRatio < 0.495f)
            mainCamera.orthographicSize = cameraSizes[2]; // 9:18.5
        else if (screenRatio < 0.55f)
            mainCamera.orthographicSize = cameraSizes[3]; // 9:18
        else
            mainCamera.orthographicSize = cameraSizes[4]; // 9:16
#elif UNITY_IOS
        float screenRatio = (float)Screen.width / Screen.height;
        
        if (screenRatio > 0.4f && screenRatio < 0.5f)
        {
            mainCamera.orthographicSize = cameraSizes[0]; // iPhone X series
        }
#endif
    }

    public void SetBallCount(int ballCount)
    {
        if (textBallCount != null)
            textBallCount.text = $"x{ballCount}";
    }

    public void Click_Pause()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_common_btn_in);
        _PopupPause?.Open();
    }

    public void SetReturnBallButton(bool value)
    {
        if (btnReturnBall == null) return;

        btnReturnBall.transform.DOKill();

        if (value)
        {
            btnReturnBall.transform.DOScale(1f, 0.1f).SetEase(Ease.OutCubic);
        }
        else
        {
            btnReturnBall.transform.DOScale(0f, 0f);
        }
    }

    public void Click_ReturnBall()
    {
        if (Player.Instance == null || Player.Instance.isReturnBall) return;
        
        Player.Instance.isReturnBall = true;
        SoundManager.Instance?.PlayEffect(SoundList.sound_play_common_sfx_ballcollect);
        Player.Instance.ReturnBall();
    }

    public void OnSpeedButtonDown()
    {
        CtrGame.Instance?.OnSpeedButtonDown();
    }

    public void OnSpeedButtonUp()
    {
        CtrGame.Instance?.OnSpeedButtonUp();
    }

    public void AddScore(int num)
    {
        PlayManager.Instance.score += num;
        StartCoroutine(ScoreAnimCo(num));
    }

    private IEnumerator ScoreAnimCo(int num)
    {
        isScoreAnim = true;
        int bScore = PlayManager.Instance.score - num;
        int targetScore = PlayManager.Instance.score;

        DOTween.To(() => bScore, x => bScore = x, targetScore, 0.5f).SetEase(Ease.OutCubic)
            .OnComplete(() => { isScoreAnim = false; });

        while (isScoreAnim)
        {
            if (textScore != null)
                textScore.text = Utility.ChangeThousandsSeparator(bScore);
            yield return null;
        }
    }

#if UNITY_ANDROID || UNITY_EDITOR
    private void Update()
    {
        bool isEscapePressed = false;

#if ENABLE_INPUT_SYSTEM
        isEscapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        isEscapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

        if (isEscapePressed)
        {
            if (_PopupPause != null && _PopupPause.isOn)
                _PopupPause.Close();
            else
                _PopupPause?.Open();
        }
    }
#endif
}