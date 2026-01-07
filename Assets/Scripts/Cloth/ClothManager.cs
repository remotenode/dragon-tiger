using UnityEngine;
using Playmex.UI;
using Playmex.Cloth.Chips;
using Playmex.Cloth.BetSpaces;
using Playmex.History.Bets;
using DG.Tweening;
using TMPro;

namespace Playmex.Cloth
{
    public class ClothManager : MonoBehaviour
    {
        public BetHistory betHistoryHandler;
        [SerializeField] private ChipPanel _chipPanel;
        [SerializeField] private BetSpace[] _betSpaces;
        [HideInInspector] public ChipSpawner chipSpawner;
        private BetLimits _betLimits;
        public float selectedValue => _chipPanel.selectedValue;
        public BetSpace[] betSpaces => _betSpaces;
        public BetLimits betLimits => _betLimits;

        public delegate void ClothDelegate();

        public event ClothDelegate OnFirstBet;
        public event ClothDelegate OnStopBet;
        private bool _firstBet = true;
        public bool betsEnabled;


        [Space(5)] [Header("Cloth Animation")] [SerializeField]
        private Animator _clothAnimator;

        [SerializeField] private Transform _clothTableTransfrom;
        [SerializeField] private float _clothAnimationDuration = 0.5f;
        [SerializeField] private float _rotationDelay = 0.2f;
        [SerializeField] private float _positionDelay = 0.0f;
        [SerializeField] private Ease _openEase = Ease.InOutQuart;
        [SerializeField] private Ease _closeEase = Ease.InOutQuart;
        [SerializeField] private Transform _openTransform;
        [SerializeField] private Transform _closedTransform;

        [Space(10)] public PercentageDial _dragonPercentage;
        public PercentageDial _tigerPercentage;
        public PercentageDial _tiePercentage;

        private void Awake()
        {
            chipSpawner = GetComponent<ChipSpawner>();
            _betLimits = GetComponent<BetLimits>();
        }

        public void Start()
        {
            foreach (BetSpace betSpace in _betSpaces)
            {
                betSpace.SetClothHandler(this);
                betSpace.chipManagerInterface.SetChipSpawner(chipSpawner);
            }
        }

        public void Clear()
        {
            foreach (BetSpace betSpace in _betSpaces)
            {
                betSpace.Clear();
            }

            _firstBet = true;
            OnStopBet?.Invoke();
        }

        public void ClickFirstBet()
        {
            if (!_firstBet) return;
            OnFirstBet?.Invoke();
            _firstBet = false;
        }

        public void OpenCloth(bool isClothOpen)
        {
            if (isClothOpen)
            {
                _clothTableTransfrom.DOLocalMove(_openTransform.position, _clothAnimationDuration)
                    .SetDelay(_positionDelay).SetEase(_openEase);
                _clothTableTransfrom.DOLocalRotate(_openTransform.rotation.eulerAngles, _clothAnimationDuration)
                    .SetDelay(_rotationDelay).SetEase(_openEase);
                _clothTableTransfrom.DOScale(_openTransform.localScale, _clothAnimationDuration)
                    .SetDelay(_positionDelay).SetEase(_openEase);
            }
            else
            {
                _clothTableTransfrom.DOLocalMove(_closedTransform.position, _clothAnimationDuration)
                    .SetDelay(_positionDelay).SetEase(_closeEase);
                _clothTableTransfrom.DOLocalRotate(_closedTransform.rotation.eulerAngles, _clothAnimationDuration)
                    .SetDelay(_rotationDelay).SetEase(_closeEase);
                _clothTableTransfrom.DOScale(_closedTransform.localScale, _clothAnimationDuration)
                    .SetDelay(_positionDelay).SetEase(_closeEase);
            }
        }
    }
}