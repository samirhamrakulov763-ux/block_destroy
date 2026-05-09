using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneType
{
    None,
    Home,
    Play,
    Result
}

public class PlayManager : Singleton<PlayManager>
{
    public SceneType sceneType = SceneType.None;
    [HideInInspector] public bool isLoadScene = false;
    [HideInInspector] public int score;
    [HideInInspector] public int turn;
    [HideInInspector] public bool isSaveGameStart = false;
    [HideInInspector] public bool isFade = false;
    [HideInInspector] public int countPlay;
    [HideInInspector] public int countBreakeBrick;
    [HideInInspector] public int countAllClear;
    [HideInInspector] public int countLuckyBonus;
    [HideInInspector] public int countHighestCombo;
    [HideInInspector] public bool isPopupOn = false;
    
    // ДОБАВЛЕНО: свойство isHaptic
    [HideInInspector] public bool isHaptic = true;

    [HideInInspector] public PanelBase panelBase;
    [HideInInspector] public CommonUI commonUI;
    public Scene scene;

    private CtrBase _ctrBase;
    private Coroutine cameraCoroutine;
    private bool isCameraSound;

    public CtrBase currentBase
    {
        get => _ctrBase;
        set => _ctrBase = value;
    }

    private void Awake()
    {
        SceneCheck();

        if (commonUI == null)
        {
            GameObject obj = Instantiate(Resources.Load("CommonUI")) as GameObject;
            if (obj != null)
            {
                commonUI = obj.GetComponent<CommonUI>();
                commonUI.transform.SetParent(transform, false);
                
                if (Camera.main != null)
                {
                    Canvas canvas = commonUI.GetComponent<Canvas>();
                    if (canvas != null)
                        canvas.worldCamera = Camera.main;
                }
            }
        }
    }

    public bool IsTouch
    {
        set 
        { 
            if (commonUI != null && commonUI.eventSystem != null)
                commonUI.eventSystem.SetActive(value); 
        }
    }

    public void LoadScene(string sceneName, bool isRefresh = false)
    {
        if (isLoadScene) return;
        isLoadScene = true;
        Time.timeScale = 1;
        StartCoroutine(LoadSceneCo(sceneName, isRefresh));
    }

    IEnumerator LoadSceneCo(string sceneName, bool isRefresh = false)
    {
        PoolManager.DestroyAllInactive(false);
        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

        if (async == null)
        {
            isLoadScene = false;
            yield break;
        }

        async.allowSceneActivation = false;

        while (async.progress < 0.9f)
            yield return null;

        async.allowSceneActivation = true;

        while (!async.isDone)
            yield return null;

        SceneCheck();

        if (cameraCoroutine != null)
        {
            isCameraSound = false;
            StopCoroutine(cameraCoroutine);
            cameraCoroutine = null;
        }

        if (commonUI != null)
        {
            Canvas canvas = commonUI.GetComponent<Canvas>();
            if (canvas != null && Camera.main != null)
                canvas.worldCamera = Camera.main;
        }

        IsTouch = true;
        isLoadScene = false;
        Time.timeScale = 1;
    }

    void SceneCheck()
    {
        string scenename = SceneManager.GetActiveScene().name;
        
        if (scenename == Data.scene_home)
            sceneType = SceneType.Home;
        else if (scenename == Data.scene_play)
            sceneType = SceneType.Play;
        else if (scenename == Data.scene_result)
            sceneType = SceneType.Result;
    }

    public string GetSceneName() => SceneManager.GetActiveScene().name;

    public void CameraSound() => StartCoroutine(CameraSoundCo());

    IEnumerator CameraSoundCo()
    {
        int num = Random.Range(5, 6);
        for (int i = 0; i < num; i++)
        {
            SoundManager.Instance?.PlayEffect(SoundList.sound_gameover_sfx_cameraflash);
            yield return new WaitForSeconds(Random.Range(0.1f, 0.3f));
        }
    }

    public void CameraSoundLoop()
    {
        isCameraSound = true;
        cameraCoroutine = StartCoroutine(CameraSoundLoopCo());
    }

    IEnumerator CameraSoundLoopCo()
    {
        while (isCameraSound)
        {
            SoundManager.Instance?.PlayEffect(SoundList.sound_gameover_sfx_cameraflash);
            yield return new WaitForSeconds(Random.Range(0.1f, 0.3f));
        }
    }
}