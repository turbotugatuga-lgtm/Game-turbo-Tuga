using UnityEngine;
#if !UNITY_WEBGL
using UnityEngine.Advertisements;
#endif

public class AdManager : MonoBehaviour
#if !UNITY_WEBGL
    , IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
#endif
{
    public static AdManager Instance;

    [Header("Game IDs")]
    public string androidGameId = "YOUR_ANDROID_GAME_ID";
    public string iOSGameId = "YOUR_IOS_GAME_ID";
    public bool testMode = true;

    [Header("Placements")]
    public string interstitialPlacement = "Interstitial_Android";
    public string rewardedPlacement = "Rewarded_Android";

    string gameId;

    void Awake()
    {
        if (Instance) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        InitializeAds();
    }

    public void InitializeAds()
    {
#if UNITY_WEBGL
        Debug.Log("[Ads] WebGL não suportado. Usando simulação.");
        UIManager.Instance?.Message("Ads indisponível no WebGL");
#else
#if UNITY_ANDROID
        gameId = androidGameId;
#elif UNITY_IOS
        gameId = iOSGameId;
#else
        gameId = androidGameId;
#endif
        if (!Advertisement.isInitialized)
            Advertisement.Initialize(gameId, testMode, this);
#endif
    }

    public void ShowInterstitial()
    {
#if UNITY_WEBGL
        UIManager.Instance?.Message("Interstitial (simulado)");
#else
        Advertisement.Load(interstitialPlacement, this);
#endif
    }

    public void ShowRewarded(System.Action onReward)
    {
#if UNITY_WEBGL
        UIManager.Instance?.Message("Rewarded (simulado): recompensa aplicada!");
        onReward?.Invoke();
#else
        _pendingReward = onReward;
        Advertisement.Load(rewardedPlacement, this);
#endif
    }

#if !UNITY_WEBGL
    System.Action _pendingReward;

    public void OnInitializationComplete() { Debug.Log("Ads init ok"); }
    public void OnInitializationFailed(UnityAdsInitializationError error, string message) { Debug.LogWarning(message); }
    public void OnUnityAdsAdLoaded(string placementId)
    {
        Advertisement.Show(placementId, this);
    }
    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message) { Debug.LogWarning(message); }
    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message) { Debug.LogWarning(message); }
    public void OnUnityAdsShowStart(string placementId) { }
    public void OnUnityAdsShowClick(string placementId) { }
    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState state)
    {
        if (placementId == rewardedPlacement && state == UnityAdsShowCompletionState.COMPLETED)
            _pendingReward?.Invoke();
    }
#endif
}
