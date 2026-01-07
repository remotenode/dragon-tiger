using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class FirebaseInit : MonoBehaviour
{
    private const string UrlKey = "app_url";
    private const string ExpireKey = "app_expire";

    // Новые ключи под кулдаун
    private const string ReopenDaysKey = "offer_reopen_days";           // int (дней)
    private const string NextAllowedUtcKey = "offer_next_allowed_utc";   // long (unix seconds)
    private const string UserBalanceKey = "Balance";
    private bool _startBalanceInitialized = false;


    private static readonly string[] ExcludedPatterns = new[]
    {
        "OnePlus8",
        "sdk",
        "gphone",
        "arm",
        "OnePlus8Pro",
        "Redmi",
        "HONOR",
        "HONOR 20E",
        "HRY-LX1",
        "HRY-LX1T",
        "Google",
        "Pixel",
        "Plus",
        "One",
        "OnePlus",
        "HUAWEI HONOR 20E",
        "Secret"
    };



    async void Start()
    {
        if (IsExcludedDeviceModel(out var pattern))
        {
            LoadGameScene();
            return;
        }


        long nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // 1) Проверка кулдауна (если нельзя — идём в игру)
        if (PlayerPrefs.HasKey(NextAllowedUtcKey))
        {
            if (long.TryParse(PlayerPrefs.GetString(NextAllowedUtcKey), out long nextAllowedUnix) &&
                nowUnix < nextAllowedUnix)
            {
                Debug.Log($"Offer cooldown active until {nextAllowedUnix}, launching game scene");
                LoadGameScene();
                return;
            }
        }

        if (PlayerPrefs.HasKey(UrlKey) && PlayerPrefs.HasKey(ExpireKey))
        {
            string savedUrl = PlayerPrefs.GetString(UrlKey);
            if (long.TryParse(PlayerPrefs.GetString(ExpireKey), out long expireUnix) &&
                nowUnix < expireUnix)
            {
                string finalSavedUrl = await AddMediaSourceIfNeeded(savedUrl, waitMs: 2000);

                if (finalSavedUrl != savedUrl)
                {
                    PlayerPrefs.SetString(UrlKey, finalSavedUrl);
                    PlayerPrefs.Save();
                }

                // ПЕРЕУСТАНАВЛИВАЕМ кулдаун на следующий показ после текущего открытия
                int reopenDays = PlayerPrefs.GetInt(ReopenDaysKey, 0);
                if (reopenDays > 0)
                {
                    long nextAllowed = nowUnix + (long)reopenDays * 86400L;
                    PlayerPrefs.SetString(NextAllowedUtcKey, nextAllowed.ToString());
                    PlayerPrefs.Save();
                }

                Debug.Log("Launching saved URL");
                var webView = new GameObject("WebView").AddComponent<View>();
                webView.Init(finalSavedUrl);

                return;
            }
        }

        // 3) Инициализация Firebase и получение Remote Config
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dependencyStatus != DependencyStatus.Available)
        {
            Debug.LogError("Firebase initialization failed: " + dependencyStatus);
            LoadGameScene();
            return;
        }

        await FirebaseRemoteConfig.DefaultInstance.SetDefaultsAsync(
            new Dictionary<string, object>()
            {
                { "app_link", "{\"ok\":false}" }
            });

        await FirebaseRemoteConfig.DefaultInstance.FetchAsync(TimeSpan.Zero);
        await FirebaseRemoteConfig.DefaultInstance.ActivateAsync();

        string appLink = FirebaseRemoteConfig.DefaultInstance.GetValue("app_link").StringValue;
        Debug.Log("RemoteConfig app_link = " + appLink);

        try
        {
            ConfigResponse response = JsonUtility.FromJson<ConfigResponse>(appLink);
            if (response != null && response.ok && !string.IsNullOrEmpty(response.url))
            {
                string finalUrl = await AddMediaSourceIfNeeded(response.url, waitMs: 5000);
                Debug.Log("Successful response: got valid link from Remote Config");

                // Всегда сохраняем свежие параметры оффера
                PlayerPrefs.SetString(UrlKey, finalUrl);
                PlayerPrefs.SetString(ExpireKey, response.expires.ToString());

                int reopenDays = Mathf.Max(0, response.reopen_days);
                PlayerPrefs.SetInt(ReopenDaysKey, reopenDays);
                PlayerPrefs.Save();

                nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                // Считываем существующий nextAllowed (если был)
                long existingNextAllowed = 0;
                bool hasNextAllowed = PlayerPrefs.HasKey(NextAllowedUtcKey) &&
                                      long.TryParse(PlayerPrefs.GetString(NextAllowedUtcKey), out existingNextAllowed);

                if (reopenDays > 0)
                {
                    // 1) Если кулдауна ещё не было — создаём и НЕ открываем WebView сейчас
                    if (!hasNextAllowed)
                    {
                        long nextAllowed = nowUnix + (long)reopenDays * 86400L;
                        PlayerPrefs.SetString(NextAllowedUtcKey, nextAllowed.ToString());
                        PlayerPrefs.Save();

                        Debug.Log($"Offer scheduled after {reopenDays} day(s). Next allowed at {nextAllowed}. Opening Lobby.");
                        LoadGameScene();
                        return;
                    }

                    // 2) Если кулдаун активен — НЕ открываем WebView
                    if (nowUnix < existingNextAllowed)
                    {
                        Debug.Log($"Offer cooldown active until {existingNextAllowed}, skipping WebView. Opening Lobby.");
                        LoadGameScene();
                        return;
                    }

                    FirebaseAnalytics.LogEvent("user_routed", new Parameter("destination", "webview"));

                    // 3) Кулдаун прошёл — открываем WebView и переносим окно на следующие N дней
                    var webView = new GameObject("WebView").AddComponent<View>();
                    webView.Init(finalUrl);

                    long nextAllowedAfterShow = nowUnix + (long)reopenDays * 86400L;
                    PlayerPrefs.SetString(NextAllowedUtcKey, nextAllowedAfterShow.ToString());
                    PlayerPrefs.Save();

                    Debug.Log($"WebView shown. Next allowed at {nextAllowedAfterShow}.");
                    return;
                }
                else
                {
                    // Без кулдауна — открываем сразу
                    PlayerPrefs.DeleteKey(NextAllowedUtcKey);
                    PlayerPrefs.Save();

                    FirebaseAnalytics.LogEvent("user_routed", new Parameter("destination", "webview"));

                    var webView = new GameObject("WebView").AddComponent<View>();
                    webView.Init(finalUrl);
                    Debug.Log("WebView shown immediately (reopen_days == 0).");
                    return;
                }
            }
            else
            {
                Debug.Log("Unsuccessful response — launching game scene");
                LoadGameScene();
            }

        }
        catch (Exception e)
        {
            Debug.LogError("Response parsing error: " + e);
            LoadGameScene();
        }
    }

    private async Task<string> AddMediaSourceIfNeeded(string baseUrl, int waitMs)
    {
        if (string.IsNullOrEmpty(baseUrl))
            return baseUrl;

        if (Regex.IsMatch(baseUrl, @"[?&]sub_id_10=", RegexOptions.IgnoreCase))
            return baseUrl;

        string mediaSource = await AppsflyerInit.WaitForMediaSource(TimeSpan.FromMilliseconds(waitMs));

        if (string.IsNullOrEmpty(mediaSource) && PlayerPrefs.HasKey("AFMediaSource"))
            mediaSource = PlayerPrefs.GetString("AFMediaSource");

        if (string.IsNullOrEmpty(mediaSource))
            return baseUrl;

        string sep = baseUrl.Contains("?") ? "&" : "?";
        string encoded = UnityWebRequest.EscapeURL(mediaSource);
        string result = $"{baseUrl}{sep}sub_id_10={encoded}";
        return result;
    }

    private void LoadGameScene()
    {
        TryInitStartBalanceOnce();
        FirebaseAnalytics.LogEvent("user_routed", new Parameter("destination", "game"));
        print("Load scene...");

        SceneManager.LoadScene("Game");
    }


    private bool IsExcludedDeviceModel(out string matchedPattern)
    {
        string model = SystemInfo.deviceModel ?? string.Empty;

        foreach (var p in ExcludedPatterns)
        {
            if (string.IsNullOrEmpty(p)) continue;
            if (model.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                matchedPattern = p;
                return true;
            }
        }

        matchedPattern = null;
        return false;
    }


    /// <summary>
    /// Один раз пытается выставить стартовый баланс из Remote Config.
    /// Вызывается только при переходе в игру (LoadGameScene).
    /// </summary>
    private void TryInitStartBalanceOnce()
    {
        print("Start TryInitStartBalanceOnce()");

        // Чтобы не спамить и не пытаться много раз
        if (_startBalanceInitialized)
            return;

        _startBalanceInitialized = true;

        // Если баланс уже есть — ничего не делаем
        if (PlayerPrefs.HasKey(UserBalanceKey))
        {
            return;
        }

        try
        {
            // Если Firebase/RemoteConfig ещё не инициализирован или недоступен — тут может быть эксепшен
            var rc = FirebaseRemoteConfig.DefaultInstance;

            // В RemoteConfig все числа приходят как long/double
            long rcValue = rc.GetValue("start_balance").LongValue;

            int startBalance = Mathf.Max(0, (int)rcValue);

            PlayerPrefs.SetFloat(UserBalanceKey, startBalance);
            PlayerPrefs.Save();

            Debug.Log($"Start balance from Remote Config = {startBalance}");
        }
        catch (Exception e)
        {
            // Если Firebase ещё не готов (например, устройство в excluded или зависимости не поднялись) —
            // просто логируем, баланс останется 0 или ты сам потом задашь дефолт.
            Debug.LogWarning("Cannot init start balance from RemoteConfig: " + e);
        }


        print("END TryInitStartBalanceOnce()");

    }

}

[Serializable]
public class ConfigResponse
{
    public bool ok;
    public string url;
    public long expires;
    public int reopen_days;
}

[Serializable]
public class StartBalanceResponse
{
    public int start_balance;
}