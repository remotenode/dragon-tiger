using System;
using System.Collections;
using UnityEngine;

namespace JV.Utils
{
    public class FunctionTimer
    {
        private class MonoHook : MonoBehaviour { }

        private Action _callback;
        private float _time;
        private bool _isActive;
        private GameObject _hookObject;

        private static GameObject _sceneHookObject;
        private static void Initialize()
        {
            if (_sceneHookObject == null)
            {
                _sceneHookObject = new GameObject("FunctionTimerHook");
                _sceneHookObject.AddComponent<MonoHook>();
            }
        }

        public static FunctionTimer Create(Action action, float time)
        {
            GameObject hookObject = new GameObject($"FunctionTimer_{_sceneHookObject.transform.childCount}", typeof(MonoHook));
            FunctionTimer timer = new FunctionTimer(action, time, hookObject);
            hookObject.transform.SetParent(_sceneHookObject.transform);

            hookObject.GetComponent<MonoHook>().StartCoroutine(timer.TimerCoroutine());

            return timer;
        }
        public static FunctionTimer Stop(int id)
        {
            FunctionTimer timer = null;
            if (_sceneHookObject != null)
            {
                timer = _sceneHookObject.transform.GetChild(id).GetComponent<FunctionTimer>();
                timer.Stop();
            }
            return timer;
        }

        private FunctionTimer(Action callback, float time, GameObject hookObject)
        {
            _callback = callback;
            _time = time;
            _isActive = true;
            _hookObject = hookObject;
        }

        public IEnumerator TimerCoroutine()
        {
            if (!_isActive)
                yield break;

            yield return new WaitForSeconds(_time);

            _callback?.Invoke();
            Stop();
        }

        public void Stop()
        {
            _isActive = false;
            GameObject.Destroy(_hookObject);
        }
    }
}
