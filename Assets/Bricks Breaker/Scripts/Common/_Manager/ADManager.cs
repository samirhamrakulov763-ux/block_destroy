using System;
using UnityEngine;
using GoogleMobileAds.Api;
using UnityEngine.SceneManagement;

public class ADManager : MonoBehaviour
{
    public static ADManager Instance { get; private set; }

    // ========== ANDROID AD UNIT IDs ==========
    private const string ANDROID_APP_ID = "ca-app-pub-4928575929411783~3365414682";
    private const string ANDROID_BANNER_ID = "ca-app-pub-4928575929411783/6435033796";
    private const string ANDROID_INTERSTITIAL_ID = "ca-app-pub-4928575929411783/9811606792";
    private const string ANDROID_CONTINUE_ID = "ca-app-pub-4928575929411783/2847314012";
    private const string ANDROID_BALL_ID = "ca-app-pub-4928575929411783/2792622475";
    private const string ANDROID_3GEM_ID = "ca-app-pub-4928575929411783/3721580827";
    private const string ANDROID_19COIN_ID = "ca-app-pub-4928575929411783/9166459133";

    // ========== IOS AD UNIT IDs ==========
    private const string IOS_APP_ID = ""; // <-- ВСТАВЬТЕ ВАШ iOS APP ID ЗДЕСЬ!
    private const string IOS_BANNER_ID = "ca-app-pub-4928575929411783/3002545462";
    private const string IOS_INTERSTITIAL_ID = "ca-app-pub-4928575929411783/6685440496";
    private const string IOS_CONTINUE_ID = "ca-app-pub-4928575929411783/7050569286";
    private const string IOS_BALL_ID = "ca-app-pub-4928575929411783/2746195488";
    private const string IOS_3GEM_ID = "ca-app-pub-4928575929411783/1600634774";
    private const string IOS_19COIN_ID = "ca-app-pub-4928575929411783/6852961457";

    // Текущие ID (выбираются автоматически по платформе)
    private string AppId => GetPlatformId(ANDROID_APP_ID, IOS_APP_ID);
    private string BannerId => GetPlatformId(ANDROID_BANNER_ID, IOS_BANNER_ID);
    private string InterstitialId => GetPlatformId(ANDROID_INTERSTITIAL_ID, IOS_INTERSTITIAL_ID);
    private string ContinueId => GetPlatformId(ANDROID_CONTINUE_ID, IOS_CONTINUE_ID);
    private string BallId => GetPlatformId(ANDROID_BALL_ID, IOS_BALL_ID);
    private string Gem3Id => GetPlatformId(ANDROID_3GEM_ID, IOS_3GEM_ID);
    private string Coin19Id => GetPlatformId(ANDROID_19COIN_ID, IOS_19COIN_ID);

    // Rewarded Ads
    private RewardedAd continueRewardedAd;
    private RewardedAd ballRewardedAd;
    private RewardedAd gemRewardedAd;
    private RewardedAd coinRewardedAd;
    private RewardedAd skinRewardedAd;
    
    private BannerView bannerView;
    private InterstitialAd interstitialAd;

    private int gameCount;
    private bool isInitialized;

    public enum RewardType
    {
        Continue,   // Продолжение игры
        Ball,       // Получить шарик
        ThreeGem,   // 3 гема
        NineteenCoin, // 19 монет
        Skin        // Для разблокировки скинов
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            InitializeAdMob();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeAdMob()
    {
        // Проверка на пустой App ID для iOS
#if UNITY_IOS
        if (string.IsNullOrEmpty(IOS_APP_ID))
        {
            Debug.LogError("iOS App ID is empty! Please set IOS_APP_ID in ADManager.cs");
            return;
        }
#endif

        MobileAds.SetiOSAppPauseOnBackground(true);
        
        MobileAds.Initialize(initStatus =>
        {
            isInitialized = true;
            LoadRewardedContinueAd();
            LoadRewardedBallAd();
            LoadRewardedGemAd();
            LoadRewardedCoinAd();
            LoadRewardedSkinAd();
            LoadInterstitialAd();
        });
    }

    // Вспомогательный метод для выбора ID по платформе
    private string GetPlatformId(string androidId, string iosId)
    {
#if UNITY_ANDROID
        return androidId;
#elif UNITY_IOS
        return iosId;
#else
        return androidId;
#endif
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        DestroyAllAds();
    }

    private void DestroyAllAds()
    {
        bannerView?.Destroy();
        continueRewardedAd?.Destroy();
        ballRewardedAd?.Destroy();
        gemRewardedAd?.Destroy();
        coinRewardedAd?.Destroy();
        skinRewardedAd?.Destroy();
        interstitialAd?.Destroy();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        DestroyCurrentBanner();
        
        if (ShouldShowBannerInScene(scene.name))
            Invoke(nameof(LoadBanner), 0.5f);
    }

    private bool ShouldShowBannerInScene(string sceneName)
    {
        string[] bannerScenes = { "1_Title", "3_Play", "4_Result" };
        foreach (string s in bannerScenes)
        {
            if (sceneName.Contains(s))
                return true;
        }
        return false;
    }

    private void DestroyCurrentBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    #region Banner Ads
    private void LoadBanner()
    {
        if (!isInitialized)
        {
            Invoke(nameof(LoadBanner), 2f);
            return;
        }

        DestroyCurrentBanner();
        
        bannerView = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        
        if (bannerView == null)
        {
            Invoke(nameof(LoadBanner), 30f);
            return;
        }
        
        bannerView.OnBannerAdLoaded += OnBannerLoaded;
        bannerView.OnBannerAdLoadFailed += OnBannerFailedToLoad;
        bannerView.LoadAd(CreateAdRequest());
    }

    private void OnBannerLoaded()
    {
        bannerView?.Show();
    }

    private void OnBannerFailedToLoad(LoadAdError error)
    {
        bannerView?.Destroy();
        bannerView = null;
        Invoke(nameof(LoadBanner), 30f);
    }

    private AdRequest CreateAdRequest() => new AdRequest();

    public void HideBanner() => bannerView?.Hide();
    
    public bool IsBannerEnabled() => ShouldShowBannerInScene(SceneManager.GetActiveScene().name);
    #endregion

    #region Rewarded Ads Loading
    private void LoadRewardedContinueAd() => LoadRewardedAd(ContinueId, ad => continueRewardedAd = ad);
    private void LoadRewardedBallAd() => LoadRewardedAd(BallId, ad => ballRewardedAd = ad);
    private void LoadRewardedGemAd() => LoadRewardedAd(Gem3Id, ad => gemRewardedAd = ad);
    private void LoadRewardedCoinAd() => LoadRewardedAd(Coin19Id, ad => coinRewardedAd = ad);
    private void LoadRewardedSkinAd() => LoadRewardedAd(BallId, ad => skinRewardedAd = ad); // Используем BallId для скинов

    private void LoadRewardedAd(string adUnitId, Action<RewardedAd> onAdLoaded)
    {
        if (!isInitialized)
        {
            Invoke(() => LoadRewardedAd(adUnitId, onAdLoaded), 2f);
            return;
        }

        var adRequest = CreateAdRequest();
        
        RewardedAd.Load(adUnitId, adRequest, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Invoke(() => LoadRewardedAd(adUnitId, onAdLoaded), 60f);
                return;
            }

            onAdLoaded?.Invoke(ad);

            ad.OnAdFullScreenContentClosed += () => LoadRewardedAd(adUnitId, onAdLoaded);
            ad.OnAdFullScreenContentFailed += _ => LoadRewardedAd(adUnitId, onAdLoaded);
        });
    }

    private void Invoke(Action action, float time) => Invoke(action.Method.Name, time);
    #endregion

    #region Show Rewarded Ads
    public void ShowRewardedAd(RewardType rewardType, Action<Reward> callback)
    {
        RewardedAd ad = GetRewardedAd(rewardType);
        
        if (ad != null && ad.CanShowAd())
        {
            ad.Show(reward => callback?.Invoke(reward));
        }
        else
        {
            callback?.Invoke(null);
            ReloadRewardedAd(rewardType);
        }
    }

    private RewardedAd GetRewardedAd(RewardType rewardType)
    {
        return rewardType switch
        {
            RewardType.Continue => continueRewardedAd,
            RewardType.Ball => ballRewardedAd,
            RewardType.ThreeGem => gemRewardedAd,
            RewardType.NineteenCoin => coinRewardedAd,
            RewardType.Skin => skinRewardedAd,
            _ => null
        };
    }

    private void ReloadRewardedAd(RewardType rewardType)
    {
        switch (rewardType)
        {
            case RewardType.Continue: LoadRewardedContinueAd(); break;
            case RewardType.Ball: LoadRewardedBallAd(); break;
            case RewardType.ThreeGem: LoadRewardedGemAd(); break;
            case RewardType.NineteenCoin: LoadRewardedCoinAd(); break;
            case RewardType.Skin: LoadRewardedSkinAd(); break;
        }
    }

    public bool IsRewardedAdReady(RewardType rewardType)
    {
        RewardedAd ad = GetRewardedAd(rewardType);
        return ad != null && ad.CanShowAd();
    }
    #endregion

    #region Interstitial Ads
    private void LoadInterstitialAd()
    {
        if (!isInitialized)
        {
            Invoke(nameof(LoadInterstitialAd), 2f);
            return;
        }

        var adRequest = CreateAdRequest();
        
        InterstitialAd.Load(InterstitialId, adRequest, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Invoke(nameof(LoadInterstitialAd), 60f);
                return;
            }

            interstitialAd = ad;
            
            interstitialAd.OnAdFullScreenContentClosed += LoadInterstitialAd;
            interstitialAd.OnAdFullScreenContentFailed += _ => LoadInterstitialAd();
        });
    }

    public void ShowInterstitialAd()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
            interstitialAd.Show();
        else
            LoadInterstitialAd();
    }

    public void CheckAndShowInterstitial()
    {
        gameCount++;
        if (gameCount >= 6)
        {
            ShowInterstitialAd();
            gameCount = 0;
        }
    }
    #endregion

    #region Compatibility
    public void ShowRewardedAd(Action<Reward> callback) => ShowRewardedAd(RewardType.Continue, callback);
    public void LoadRewardedAd() => LoadRewardedContinueAd();
    #endregion
}