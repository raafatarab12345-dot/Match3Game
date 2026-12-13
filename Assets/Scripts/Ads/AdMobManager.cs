using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class AdMobManager : MonoBehaviour
{
    public static AdMobManager Instance { get; private set; }

    [Header("Ad Unit IDs (from AdMob Console)")]
    [SerializeField] string bannerId = "ca-app-pub-3940256099942544/6300978111";
    [SerializeField] string interstitialId = "ca-app-pub-3940256099942544/1033173712";
    [SerializeField] string rewardedId = "ca-app-pub-3940256099942544/5224354917";

    [Header("Settings")]
    [SerializeField] bool testMode = true;
    [SerializeField] int interstitialInterval = 3;

    BannerView bannerView;
    InterstitialAd interstitialAd;
    public RewardedAd rewardedAd;
    int levelsSinceLastInterstitial = 0;
    bool isInitialized = false;

    public event Action OnRewardedSuccess;
    public event Action OnRewardedFailed;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob initialized");
            isInitialized = true;
            LoadAllAds();
        });
    }

    void LoadAllAds()
    {
        LoadBanner();
        LoadInterstitial();
        LoadRewarded();
    }

    #region Banner
    public void LoadBanner()
    {
        if (bannerView != null) bannerView.Destroy();

        bannerView = new BannerView(bannerId, AdSize.SmartBanner, AdPosition.Bottom);

        bannerView.OnBannerAdLoaded += () => Debug.Log("Banner loaded");
        bannerView.OnBannerAdLoadFailed += (err) =>
        {
            Debug.LogWarning($"Banner failed: {err.LoadAdError.GetMessage()}");
            Invoke(nameof(LoadBanner), 30f);
        };
        bannerView.OnAdPaid += (val) => Debug.Log($"Banner paid: {val.ValueMicros / 1_000_000f}$");

        var request = GetRequest();
        bannerView.LoadAd(request);
    }

    public void ShowBanner() => bannerView?.Show();
    public void HideBanner() => bannerView?.Hide();
    public void DestroyBanner() => bannerView?.Destroy();
    #endregion

    #region Interstitial
    public void LoadInterstitial()
    {
        if (interstitialAd != null) interstitialAd.Destroy();

        InterstitialAd.Load(interstitialId, GetRequest(), (ad, err) =>
        {
            if (err != null || ad == null)
            {
                Debug.LogWarning($"Interstitial failed: {err?.GetMessage()}");
                Invoke(nameof(LoadInterstitial), 30f);
                return;
            }
            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += () => LoadInterstitial();
            interstitialAd.OnAdFullScreenContentFailed += (err) =>
            {
                Debug.LogWarning($"Interstitial show failed: {err.GetMessage()}");
                LoadInterstitial();
            };
            Debug.Log("Interstitial loaded");
        });
    }

    public void ShowInterstitialIfReady(Action onClosed = null)
    {
        levelsSinceLastInterstitial++;

        if (levelsSinceLastInterstitial >= interstitialInterval && interstitialAd != null && interstitialAd.CanShowAd())
        {
            levelsSinceLastInterstitial = 0;
            interstitialAd.OnAdFullScreenContentClosed += () => onClosed?.Invoke();
            interstitialAd.Show();
        }
        else
        {
            onClosed?.Invoke();
        }
    }
    #endregion

    #region Rewarded
    public void LoadRewarded()
    {
        if (rewardedAd != null) rewardedAd.Destroy();

        RewardedAd.Load(rewardedId, GetRequest(), (ad, err) =>
        {
            if (err != null || ad == null)
            {
                Debug.LogWarning($"Rewarded failed: {err?.GetMessage()}");
                Invoke(nameof(LoadRewarded), 30f);
                return;
            }
            rewardedAd = ad;
            rewardedAd.OnAdFullScreenContentClosed += () => LoadRewarded();
            rewardedAd.OnAdFullScreenContentFailed += (err) => LoadRewarded();
            Debug.Log("Rewarded loaded");
        });
    }

    public void ShowRewarded(string placement = "default")
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((reward) =>
            {
                Debug.Log($"Rewarded: {reward.Type} x{reward.Amount}");
                OnRewardedSuccess?.Invoke();
            });
        }
        else
        {
            Debug.Log("Rewarded not ready");
            OnRewardedFailed?.Invoke();
        }
    }
    #endregion

    AdRequest GetRequest()
    {
        var builder = new AdRequest.Builder();
        if (testMode)
        {
            builder.AddTestDevice("YOUR_DEVICE_ID_HERE");
        }
        return builder.Build();
    }

    [ContextMenu("Force Load All")] void ForceLoad() => LoadAllAds();
    [ContextMenu("Show Test Interstitial")] void TestInterstitial() => ShowInterstitialIfReady();
    [ContextMenu("Show Test Rewarded")] void TestRewarded() => ShowRewarded();
}