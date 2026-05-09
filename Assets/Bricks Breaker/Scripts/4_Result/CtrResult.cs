using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CtrResult : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject buttonHome;
    [SerializeField] private GameObject buttonPlay;
    [SerializeField] private TextMeshProUGUI textScore;
    [SerializeField] private TextMeshProUGUI textBestScore;
    [SerializeField] private TextMeshProUGUI textTurn;
    [SerializeField] private GameObject objRibon;
    [SerializeField] private GameObject coinObject;
    [SerializeField] private TextMeshProUGUI textCoin;
    [SerializeField] private TextMeshProUGUI levelupText;
    [SerializeField] private Slider slideExpBar;
    [SerializeField] private TextMeshProUGUI textLv;

    [Header("Settings")]
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private float expBarDuration = 0.5f;
    [SerializeField] [Range(0, 100)] private int adShowChance = 25;

    // Experience multipliers
    private const float EXP_TURN_MULTIPLIER = 4f;
    private const float EXP_SCORE_MULTIPLIER = 0.04f;
    private const float EXP_LUCKY_MULTIPLIER = 9f;
    private const float EXP_ALLCLEAR_MULTIPLIER = 9f;

    // Coin multipliers
    private const int COIN_TURN_MULTIPLIER = 1;
    private const float COIN_SCORE_MULTIPLIER = 0.002f;
    private const int COIN_LUCKY_MULTIPLIER = 5;
    private const int COIN_ALLCLEAR_MULTIPLIER = 5;

    private int score;
    private int bestScore;
    private int turn;
    private bool isShow;
    private bool isExpAnimation;
    private bool sliderAnim;

    private void Awake()
    {
        PlayManager.Instance.countPlay++;
        GameData.SaveData();

        InitializeUI();
        SetupValues();
    }

    private void InitializeUI()
    {
        objRibon.transform.DOScale(0f, 0f);
        buttonHome.transform.DOScale(0f, 0f);
        buttonPlay.transform.DOScale(0f, 0f);
        coinObject.transform.DOScale(0f, 0f);
        levelupText.DOFade(0f, 0f);

        slideExpBar.value = GameData.PlayerExp / GameData.PlayerMaxExp;
        textLv.text = GameData.PlayerLevel.ToString();
    }

    private void SetupValues()
    {
        bestScore = GameData.BestScore;
        score = GameData.Score = PlayManager.Instance.score;
        turn = GameData.Turn = PlayManager.Instance.turn;

        textTurn.text = $"Turn {PlayManager.Instance.turn}";
        textBestScore.text = Utility.ChangeThousandsSeparator(bestScore);
    }

    private void Start()
    {
        PlayManager.Instance.commonUI._CoinGem.Hide();
        SoundManager.Instance.PlayEffect(SoundList.sound_gameover_sfx_default);
        gameObject.SetActive(true);

        ADManager.Instance?.CheckAndShowInterstitial();

        StartCoroutine(ShowResultCo());
    }

    private IEnumerator ShowResultCo()
    {
        isShow = true;

        // Score animation
        float time = animationDuration;
        int playScore = PlayManager.Instance.score;
        DOTween.To(() => score, x => score = x, playScore, time).SetEase(Ease.Linear);

        SoundManager.Instance.PlayEffectLoop(SoundList.sound_result_sfx_score);
        
        while (time > 0)
        {
            time -= Time.deltaTime;
            textScore.text = Utility.ChangeThousandsSeparator(score);
            yield return null;
        }

        textScore.text = Utility.ChangeThousandsSeparator(playScore);

        // New high score handling
        if (playScore > bestScore)
        {
            yield return StartCoroutine(HandleNewHighScore(playScore));
        }

        SoundManager.Instance.StopEffectLoop();
        SetADs();
        textBestScore.text = Utility.ChangeThousandsSeparator(playScore);

        // Calculate and apply rewards
        if (PlayManager.Instance.countBreakeBrick > 0)
        {
            CalculateAndApplyRewards();
        }

        while (isExpAnimation)
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        // Show buttons
        buttonHome.transform.DOScale(1f, 0.25f).SetEase(Ease.OutCubic);
        yield return new WaitForSeconds(0.1f);
        buttonPlay.transform.DOScale(1f, 0.25f).SetEase(Ease.OutCubic);

        isShow = false;
    }

    private IEnumerator HandleNewHighScore(int newScore)
    {
        SoundManager.Instance.PlayEffectLoop(SoundList.sound_result_sfx_score);
        PlayManager.Instance.CameraSoundLoop();

        float time = animationDuration;
        objRibon.SetActive(true);
        SoundManager.Instance.PlayEffect(SoundList.sound_gameover_sfx_newhighscore);
        objRibon.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);

        yield return new WaitForSeconds(0.2f);
        
        DOTween.To(() => bestScore, x => bestScore = x, newScore, time).SetEase(Ease.Linear);

        while (time > 0)
        {
            time -= Time.deltaTime;
            textBestScore.text = Utility.ChangeThousandsSeparator(bestScore);
            yield return null;
        }

        GameData.BestScore = newScore;
        GameData.BestTurn = turn;
        GameData.SaveLocalScore(newScore);
    }

    private void CalculateAndApplyRewards()
    {
        float sTurn = PlayManager.Instance.turn;
        float sScore = PlayManager.Instance.score;
        float sLucky = PlayManager.Instance.countLuckyBonus;
        float sAllClear = PlayManager.Instance.countAllClear;

        float getExp = (EXP_TURN_MULTIPLIER * sTurn) + 
                      (EXP_SCORE_MULTIPLIER * sScore) +
                      (EXP_LUCKY_MULTIPLIER * sLucky) + 
                      (EXP_ALLCLEAR_MULTIPLIER * sAllClear);

        float getCoin = (COIN_TURN_MULTIPLIER * sTurn) + 
                       (COIN_SCORE_MULTIPLIER * sScore) +
                       (COIN_LUCKY_MULTIPLIER * sLucky) + 
                       (COIN_ALLCLEAR_MULTIPLIER * sAllClear);

        GetExp(getExp);
        GetCoin((int)getCoin);
    }

    public void GetCoin(int value = 0)
    {
        textCoin.text = Utility.ChangeThousandsSeparator(value);
        GameData.Coin += value;
        coinObject.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
    }

    public void GetExp(float addExp)
    {
        if (sliderAnim) return;
        sliderAnim = true;
        isExpAnimation = true;

        float resultExp = GameData.PlayerExp + addExp;

        if (resultExp >= GameData.PlayerMaxExp)
        {
            float remainingExp = resultExp - GameData.PlayerMaxExp;

            slideExpBar.DOValue(1f, expBarDuration).SetEase(Ease.Linear).OnComplete(() =>
            {
                sliderAnim = false;
                LevelUp();

                if (remainingExp <= 0)
                {
                    isExpAnimation = false;
                }
                else
                {
                    GetExp(remainingExp);
                }
            });
        }
        else
        {
            float targetValue = resultExp / GameData.PlayerMaxExp;
            slideExpBar.DOValue(targetValue, expBarDuration).SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    sliderAnim = false;
                    isExpAnimation = false;
                });
            GameData.PlayerExp = resultExp;
        }
    }

    private void LevelUp()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_result_sfx_levelup);

        if (!levelupText.gameObject.activeSelf)
        {
            levelupText.gameObject.SetActive(true);
            levelupText.DOFade(1f, 0.25f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
        }

        GameData.PlayerLevel++;
        GameData.PlayerExp = 0;
        slideExpBar.value = 0;
        textLv.text = GameData.PlayerLevel.ToString();
    }

    private void SetADs()
    {
        GameData.RandomADs = Random.Range(0, 100) < adShowChance;
    }

    public void ClickReplay()
    {
        PlayManager.Instance.IsTouch = false;
        // Add rewarded ad logic here if needed
        // RePlay();
    }

    private void RePlay()
    {
        PlayManager.Instance.isSaveGameStart = true;
        PlayManager.Instance.LoadScene(Data.scene_play);
    }

    public void Click_Home()
    {
        if (isShow) return;
        
        PlayManager.Instance.IsTouch = false;
        SoundManager.Instance.PlayEffect(SoundList.sound_common_btn_in);
        PlayManager.Instance.LoadScene(Data.scene_home);
    }

    public void Click_Play()
    {
        if (isShow) return;
        
        PlayManager.Instance.IsTouch = false;
        SoundManager.Instance.PlayEffect(SoundList.sound_common_btn_in);
        PlayManager.Instance.LoadScene(Data.scene_play);
    }

#if UNITY_ANDROID
    private void Update()
    {
        bool isEscapePressed = false;

#if ENABLE_INPUT_SYSTEM
        isEscapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        isEscapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

        if (isEscapePressed && !isShow)
        {
            Click_Home();
        }
    }
#endif
}