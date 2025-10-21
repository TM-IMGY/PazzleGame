using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using System;
using UnityEngine.SceneManagement;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    [Header("AdMob Unit IDs")]
    [SerializeField] private string bannerId = "ca-app-pub-3940256099942544/6300978111";
    [SerializeField] private string interstitialId = "ca-app-pub-3940256099942544/1033173712";
    [SerializeField] private string rewardedId = "ca-app-pub-3940256099942544/5224354917";

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private Action onRewardedSuccess;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob SDK Initialized");
            LoadBannerAd();
            LoadInterstitialAd();
            LoadRewardedAd();
        });
    }

    #region Banner

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        try
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[AdManager] OnDisable exception: {e.Message}");
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // ゲームシーンだけで表示
        if (scene.name == "GameScene")
        {
            ShowBanner();
        }
        else
        {
            HideBanner();
        }
    }

    private void LoadBannerAd()
    {
        AdSize customSize = new AdSize(320, 50);
        bannerView = new BannerView(bannerId, customSize, AdPosition.Bottom);
        AdRequest adRequest = new AdRequest();
    }

    public void ShowBanner()
    {
        if (bannerView == null)
        {
            LoadBannerAd();
            bannerView?.LoadAd(new AdRequest());
        }
        bannerView?.Show();
    }

    public void HideBanner()
    {
        bannerView?.Hide();
    }

    #endregion

    #region  Interstitial

    private void LoadInterstitialAd()
    {
        AdRequest adRequest = new AdRequest();

        InterstitialAd.Load(interstitialId, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Interstitial load failed: " + error);
                return;
            }

            interstitialAd = ad;
            Debug.Log("Interstitial loaded.");
        });
    }

    public void ShowInterstitial()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
            LoadInterstitialAd(); // 再読み込み
        }
        else
        {
            Debug.Log("Interstitial not ready.");
        }
    }

    #endregion

    #region  Rewarded

    private void LoadRewardedAd()
    {
        AdRequest adRequest = new AdRequest();

        RewardedAd.Load(rewardedId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Rewarded ad load failed: " + error);
                return;
            }

            rewardedAd = ad;
            Debug.Log("Rewarded ad loaded.");
        });
    }

    public void ShowRewarded(Action onSuccess)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            onRewardedSuccess = onSuccess;
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log($"Reward received: {reward.Amount} {reward.Type}");
                onRewardedSuccess?.Invoke();
                onRewardedSuccess = null;
                LoadRewardedAd(); // 再ロード
            });
        }
        else
        {
            Debug.Log("Rewarded ad not ready.");
        }
    }

    #endregion
}
