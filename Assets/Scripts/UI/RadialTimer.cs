using System;
using System.Collections;
using Playmex.GameLoop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class RadialTimer : MonoBehaviour
    {
        [SerializeField] private float _maxTime = 10;
        [SerializeField] private Image _rim;
        [SerializeField] private TMP_Text _counter;
        [SerializeField] private TMP_Text _label;
        private float _currentTime;
        private bool _closingTrigger;

        public bool running = false;

        private Action _stopDelegate;
        private Action _closingDelegate;

        public void StartTimer(float maxTime, Action onBetClosing = null, Action onStopDelegate = null)
        {
            _closingDelegate = onBetClosing;
            _stopDelegate = onStopDelegate;

            _currentTime = maxTime;
            _maxTime = maxTime;
            _counter.text = _currentTime.ToString("00");
            _rim.fillAmount = 1;
            _label.text = "Place your Bets";

            _closingTrigger = true;
            
            running = true;
        }

        private void Update()
        {
            if (!running) return;

            _currentTime -= Time.deltaTime;
            _counter.text = Mathf.FloorToInt(_currentTime).ToString("00");
            _rim.fillAmount = _currentTime / _maxTime;

            switch (_currentTime)
            {
                case <= 2 when _closingTrigger:
                    _closingTrigger = false;
                    _label.text = "Bets closing";
                    _closingDelegate?.Invoke();
                    break;
                case <= 0:
                    _rim.fillAmount = 0;
                    _stopDelegate?.Invoke();
                    gameObject.SetActive(false);
                    break;
            }
        }

        public void StopTimer()
        {
            running = false;
            _rim.fillAmount = 0;
            gameObject.SetActive(false);
        }
    }
}