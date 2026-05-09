using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CtrGame : CtrBase
{
    private static CtrGame _instance;
    public static CtrGame Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<CtrGame>();
            return _instance;
        }
    }

    [Header("Game Settings")]
    public TiltCamera tiltCamera;
    public SpeedManager speedManager;

    [Header("Audio")]
    [SerializeField] private AudioSource audio;
    [SerializeField] private AudioClip clip;

    [HideInInspector] public bool isStart;
    [HideInInspector] public bool isGameOver;
    [HideInInspector] public int turnScore;
    [HideInInspector] public int turnCount = 1;
    [HideInInspector] public bool isContinue;
    [HideInInspector] public int comboCount;
    [HideInInspector] public bool isAllClear;

    private int shotSoundCount;
    private bool isLock;
    private float gameStartTime;
    private const int MAX_SHOT_SOUNDS = 2;

    public bool IsLock
    {
        get
        {
            if (!isStart) return true;
            if (Player.Instance != null && Player.Instance.activeBall.Count > 0) return true;
            if (isGameOver) return true;
            return isLock;
        }
        set { isLock = value; }
    }

    private void Awake()
    {
        InitializeGameData();
        
        if (speedManager == null)
            speedManager = FindObjectOfType<SpeedManager>();
    }

    private void InitializeGameData()
    {
        IsLock = true;

        PlayManager.Instance.countPlay = 0;
        PlayManager.Instance.countBreakeBrick = 0;
        PlayManager.Instance.countAllClear = 0;
        PlayManager.Instance.countLuckyBonus = 0;
        PlayManager.Instance.countHighestCombo = 0;

        // 🔥 ТЕСТОВЫЙ РЕЖИМ ДЛЯ ПРОВЕРКИ ЦИКЛИЧЕСКОЙ СИСТЕМЫ
        // Стартуем с 999 волны для теста спрайтов
        turnCount = 999;
        PlayManager.Instance.score = 60000;
        
        if (CtrUI.Instance.textTurn != null)
            CtrUI.Instance.textTurn.text = turnCount.ToString();
        if (CtrUI.Instance.textScore != null)
            CtrUI.Instance.textScore.text = Utility.ChangeThousandsSeparator(PlayManager.Instance.score);
        
        // Устанавливаем количество мячей
        Player.Instance.ballCount = turnCount;
        Player.Instance.ballMaxCount = turnCount;
        
        Debug.Log($"🔥 TEST MODE: Started at wave {turnCount} with score {PlayManager.Instance.score}");
        Debug.Log($"Health: {turnCount} → Sprite index: {(turnCount - 1) % 29} → box_{(turnCount - 1) % 29}");
    }

    private IEnumerator Start()
    {
        gameStartTime = Time.time;
        PlayManager.Instance.commonUI._CoinGem.Hide();

        Player.Instance.SetData();
        yield return new WaitForSeconds(0.01f);
        
        CtrBlock.Instance.SpwanBlock(0, turnCount);
        yield return new WaitForSeconds(0.5f);
        
        isStart = true;
        IsLock = false;
    }

    private void OnDestroy()
    {
        ADManager.Instance?.HideBanner();
    }

    public void NextTurn()
    {
        isLock = true;
        turnCount++;
        CtrUI.Instance.SetTurn(turnCount);
        StartCoroutine(NextTurnCo());
    }

    private IEnumerator NextTurnCo()
    {
        CtrUI.Instance.AddScore(turnScore);
        yield return new WaitForSeconds(0.2f);
        CtrBlock.Instance.NextTurn();
    }

    public void NextTurnMoveEnd()
    {
        if (isGameOver) return;

        if (CtrUI.Instance._ComboEffectText.isAllClear)
        {
            isAllClear = true;
            CtrUI.Instance._ComboEffectText.isAllClear = false;
        }
        else
        {
            CtrUI.Instance._ComboEffectText.allClearCount = 0;
            isAllClear = false;
        }

        CtrUI.Instance.NextTurnReady();
        turnScore = 0;
        comboCount = 0;
        IsLock = false;
        Player.Instance.guideLine?.GuidelineOn();
    }

    public void Continue()
    {
        if (isContinue) return;
        isContinue = true;

        SoundManager.Instance?.ResumeBGM();
        CtrUI.Instance._PopupContinue?.Close();
        StartCoroutine(ContinueCo());
    }

    private IEnumerator ContinueCo()
    {
        List<BlockGroup> blocksToDestroy = new List<BlockGroup>(CtrBlock.Instance.blockGroups);
        
        for (int i = 0; i < blocksToDestroy.Count; i++)
        {
            if (blocksToDestroy[i] != null)
            {
                blocksToDestroy[i].Destory(true);
                yield return new WaitForSeconds(0.03f);
            }
        }
        
        yield return new WaitForSeconds(0.1f);
        Player.Instance.ContinuePlayer();
    }

    public void GameOver()
    {
        isGameOver = true;
        PlayManager.Instance.turn = turnCount;
        SoundManager.Instance?.PauseBGM();

        if (isContinue)
        {
            PlayManager.Instance.LoadScene(Data.scene_result);
        }
        else
        {
            CtrUI.Instance._PopupContinue.Open();
        }
    }

    public void ShotSound()
    {
        if (shotSoundCount > MAX_SHOT_SOUNDS) return;
        
        shotSoundCount++;
        audio.volume = Data.VolumeEffect;
        audio.PlayOneShot(clip);
        StartCoroutine(RemoveSoundCo(clip.length));
    }

    private IEnumerator RemoveSoundCo(float time)
    {
        yield return new WaitForSeconds(time);
        if (shotSoundCount > 0) shotSoundCount--;
    }

    public void OnSpeedButtonDown()
    {
        if (speedManager != null && isStart && !isGameOver)
        {
            speedManager.StartFastSpeed();
        }
    }

    public void OnSpeedButtonUp()
    {
        if (speedManager != null)
        {
            speedManager.StopFastSpeed();
        }
    }
}