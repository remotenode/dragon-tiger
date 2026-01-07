using System;
using System.Collections;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    [Header("Ad Unit Ids")]
    [SerializeField] private string androidAdUnitId = "ca-app-pub-7850961348081827/6758080070";
    [SerializeField] private string iosAdUnitId = "ca-app-pub-7850961348081827/7477279078"; // поставь свой iOS rewarded id

    private RewardedAd _rewardedAd;
    private string _adUnitId;

    private bool _initialized;
    private bool _isLoading;
    private bool _isShowing;

    private int _loadAttempt;
    private Coroutine _retryCoroutine;

    private void Awake()
    {
#if UNITY_ANDROID
        _adUnitId = androidAdUnitId;
#elif UNITY_IOS
        _adUnitId = iosAdUnitId;
#else
        _adUnitId = "unexpected_platform";
#endif

        // КЛЮЧЕВО: события AdMob на Unity main thread (иначе на части девайсов ловят краши при работе с Unity API из колбэков)
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
    }

    private void Start()
    {
        MobileAds.Initialize(_ =>
        {
            _initialized = true;
            Debug.Log("AdMob initialized");
            LoadRewardedAd();
        });
    }

    public bool IsRewardedReady =>
        _rewardedAd != null && _rewardedAd.CanShowAd();

    public void LoadRewardedAd()
    {
        if (!_initialized) return;
        if (_isLoading) return;

        // Если уже есть готовая — не перегружаем
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
            return;

        _isLoading = true;

        Debug.Log("Loading RewardedAd...");
        var request = new AdRequest();

        RewardedAd.Load(_adUnitId, request, (RewardedAd ad, LoadAdError loadError) =>
        {
            _isLoading = false;

            if (loadError != null || ad == null)
            {
                Debug.LogWarning($"Failed to load rewarded: {loadError}");
                ScheduleRetryLoad();
                return;
            }

            // На всякий: если старый остался — уничтожим
            DestroyRewardedAd();

            _rewardedAd = ad;
            _loadAttempt = 0;

            Debug.Log("RewardedAd loaded.");
            RegisterCallbacks(_rewardedAd);
        });
    }

    public void ShowRewardedAd(Action onReward = null)
    {
        if (_isShowing)
        {
            Debug.LogWarning("Rewarded is already showing.");
            return;
        }

        if (_rewardedAd == null || !_rewardedAd.CanShowAd())
        {
            Debug.LogWarning("Rewarded not ready yet. Loading...");
            LoadRewardedAd();
            return;
        }

        _isShowing = true;

        // НЕЛЬЗЯ переиспользовать ad после Show(), поэтому сохраняем локально и обнуляем поле сразу
        var adToShow = _rewardedAd;
        _rewardedAd = null;

        adToShow.Show(reward =>
        {
            Debug.Log($"User earned reward: {reward.Amount} {reward.Type}");

            try
            {
                onReward?.Invoke();
                GrantReward();
            }
            catch (Exception e)
            {
                // Лучше поймать исключение тут, чем получать нестабильное поведение на IL2CPP/части устройств
                Debug.LogError($"Exception in reward callback: {e}");
            }
        });
    }

    private void RegisterCallbacks(RewardedAd ad)
    {
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded opened.");
        };

        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded clicked.");
        };

        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Impression recorded.");
        };

        ad.OnAdPaid += (AdValue v) =>
        {
            Debug.Log($"Paid: {v.Value} {v.CurrencyCode}");
        };

        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded closed.");

            _isShowing = false;

            // ВАЖНО: освобождаем объект
            SafeDestroyAd(ad);

            // Предзагрузка следующей
            LoadRewardedAd();
        };

        ad.OnAdFullScreenContentFailed += (AdError err) =>
        {
            Debug.LogWarning($"Show failed: {err}");

            _isShowing = false;

            // ВАЖНО: освобождаем объект
            SafeDestroyAd(ad);

            // Попробуем загрузить заново
            LoadRewardedAd();
        };
    }

    private void ScheduleRetryLoad()
    {
        // Exponential backoff: 2, 4, 8, 16, 32, 60...
        _loadAttempt++;
        var delay = Mathf.Min(60f, Mathf.Pow(2f, _loadAttempt));

        if (_retryCoroutine != null)
            StopCoroutine(_retryCoroutine);

        _retryCoroutine = StartCoroutine(RetryAfter(delay));
    }

    private IEnumerator RetryAfter(float delay)
    {
        Debug.Log($"Retry loading rewarded in {delay:0}s...");
        yield return new WaitForSeconds(delay);
        _retryCoroutine = null;
        LoadRewardedAd();
    }

    private void SafeDestroyAd(RewardedAd ad)
    {
        try
        {
            ad?.Destroy();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Destroy rewarded exception: {e}");
        }
    }

    private void DestroyRewardedAd()
    {
        if (_rewardedAd != null)
        {
            SafeDestroyAd(_rewardedAd);
            _rewardedAd = null;
        }
    }

    private void OnApplicationPause(bool pause)
    {
        // На возврате в приложение часто стоит убедиться, что реклама подготовлена
        if (!pause)
        {
            if (_rewardedAd == null && !_isLoading)
                LoadRewardedAd();
        }
    }

    private void OnDestroy()
    {
        if (_retryCoroutine != null)
        {
            StopCoroutine(_retryCoroutine);
            _retryCoroutine = null;
        }

        DestroyRewardedAd();
    }

    private void GrantReward()
    {
        Debug.Log("🎁 Reward granted to player!");
        // TODO: начислить игроку валюту/жизни и т.п. (UI/PlayerPrefs/сцены теперь безопаснее, т.к. события на main thread)
    }
}
