using TMPro;
using DG.Tweening;
using Playmex.Cloth.BetSpaces;
using UnityEngine;

namespace Playmex.Cloth
{
    public class BetLimits : MonoBehaviour
    {
        [SerializeField] private float _minBet = 1;
        [SerializeField] private float _maxBet = 1000;
        [SerializeField] private TMP_Text _minBetText;
        [SerializeField] private TMP_Text _maxBetText;
        [SerializeField] private CanvasGroup _localBetPanel;
        [SerializeField] private TMP_Text _localBetText;

        private void Start()
        {
            _minBetText.text = $"Min: {_minBet:C0}";
            _maxBetText.text = $"Max: {_maxBet:C0}";
        }

        public bool CheckLimit(float value)
        {
            if (value < _minBet)
            {
                Sequence minSequence = DOTween.Sequence();
                minSequence
                    .Append(_minBetText.transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f))
                    .Join(_minBetText.DOColor(Color.red, 0.2f))
                    .Append(_minBetText.DOColor(Color.white, 0.2f));

                return false;
            }

            if (!(value > _maxBet))
                return true;

            ShowLocalBetPanel(_maxBet);
            Sequence maxSequence = DOTween.Sequence();
            maxSequence
                .Append(_maxBetText.transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f))
                .Join(_maxBetText.DOColor(Color.red, 0.2f))
                .Append(_maxBetText.DOColor(Color.white, 0.2f));
            return false;
        }

        public void CheckVersus(string betSpaceName)
        {
            _localBetPanel.DOKill();
            _localBetPanel.alpha = 0;
            _localBetPanel.DOFade(1, 1f).SetLoops(2, LoopType.Yoyo);
            _localBetText.text = $"You can not bet if {betSpaceName} is playing.";
        }

        public void ShowLocalBetPanel(float limit)
        {
            _localBetPanel.DOKill();
            _localBetPanel.alpha = 0;
            _localBetPanel.DOFade(1, 1f).SetLoops(2, LoopType.Yoyo);
            _localBetText.text = $"Limit bet of {limit:C0}";
        }
    }
}