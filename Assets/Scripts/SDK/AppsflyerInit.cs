using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AppsFlyerSDK;
using System;
using System.Threading.Tasks;

public class AppsflyerInit : MonoBehaviour
{
    public string DevKey;


    private const string PlayerPrefsMediaSourceKey = "AFMediaSource";

    private static string _mediaSource;
    private static TaskCompletionSource<string> _mediaTcs;


    void Awake()
    {
        if (string.IsNullOrEmpty(_mediaSource) && PlayerPrefs.HasKey(PlayerPrefsMediaSourceKey))
            _mediaSource = PlayerPrefs.GetString(PlayerPrefsMediaSourceKey);
    }


    void Start()
    {

#if UNITY_IOS
        AppsFlyer.initSDK(DevKey, "id6752260403", this);
#elif UNITY_ANDROID
        AppsFlyer.initSDK(DevKey, null, this);
#endif

        AppsFlyer.startSDK();
    }


    public static async Task<string> WaitForMediaSource(TimeSpan timeout)
    {
        if (!string.IsNullOrEmpty(_mediaSource))
            return _mediaSource;

        if (_mediaTcs == null || _mediaTcs.Task.IsCompleted)
            _mediaTcs = new TaskCompletionSource<string>();

        var completed = await Task.WhenAny(_mediaTcs.Task, Task.Delay(timeout));
        return completed == _mediaTcs.Task ? _mediaTcs.Task.Result : null;
    }


    public void onConversionDataSuccess(string conversionData)
    {
        Debug.Log("Conversion data: " + conversionData);

        try
        {
            Dictionary<string, object> data = AppsFlyer.CallbackStringToDictionary(conversionData);

            string afStatus = data != null && data.ContainsKey("af_status") ? data["af_status"]?.ToString() : null;
            if (!string.IsNullOrEmpty(afStatus) && string.Equals(afStatus, "Non-organic", StringComparison.OrdinalIgnoreCase))
            {
                string mediaSource = data.ContainsKey("media_source") ? data["media_source"]?.ToString() : null;
                if (!string.IsNullOrEmpty(mediaSource))
                {
                    _mediaSource = mediaSource;
                    PlayerPrefs.SetString(PlayerPrefsMediaSourceKey, _mediaSource);
                    PlayerPrefs.Save();
                    _mediaTcs?.TrySetResult(_mediaSource);
                    return;
                }
            }

            _mediaTcs?.TrySetResult(null);
        }
        catch (Exception e)
        {
            Debug.LogError("Parse conversionData error: " + e);
            _mediaTcs?.TrySetResult(null);
        }
    }

    public void onConversionDataFail(string error)
    {
        Debug.LogError("Conversion data error: " + error);
    }

    public void onAppOpenAttribution(string attributionData)
    {
        Debug.Log("App opened via deep link: " + attributionData);
    }

    public void onAppOpenAttributionFailure(string error)
    {
        Debug.LogError("Deep link attribution error: " + error);
    }
}
