using UnityEngine;
using DG.Tweening;
using Game.Scripts.UI;
using Playmex.Game.Data;
using TMPro;
using UnityEngine.UI;

namespace Playmex.UI
{
    public class UIHandler : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private ChipPanel _chipPanel;
        [SerializeField] private CanvasGroup _buttonsPanel;
        [SerializeField] private OutcomePanel _outcomePanel;
        [SerializeField] private TextMeshProUGUI _betText;
        [SerializeField] private TextMeshProUGUI _labelBetText;
        [SerializeField] private Image _betBackground;

        [Space(10)]
        [SerializeField] private Vector2 _buttonsOriginalPosition = new Vector2(0, 0);
        [SerializeField] private Vector2 _buttonsFinalPosition = new Vector2(0, -100);
        
        public GameObject timerObject;
        public RadialTimer timer;
        
        public void ShowOutcome(GameResult result, float winnings)
        {
            _outcomePanel.ShowOutcome(result, winnings);
        }
        public void HideOutcome()
        {
            _outcomePanel.HideOutcome();
        }
        public void ShowChips(bool show)
        {
            _chipPanel.isActive = show;
        }
        public void EnableButtons(bool enable)
        {
            RectTransform buttonsRect = _buttonsPanel.GetComponent<RectTransform>();
            buttonsRect.DOAnchorPos(enable ? _buttonsOriginalPosition : _buttonsFinalPosition, .5f).SetEase(Ease.OutSine);
            _buttonsPanel.interactable = enable;
        }
        public void SetBetText(float bet)
        {
            _betBackground.DOFade(0, .2f).SetEase(Ease.InQuad);
            _betText.text = bet.ToString("C2");

            _labelBetText.text = "Total bet";
        }
        public void SetLastWin(float win)
        {
            _betText.text = win.ToString("C2");
            _labelBetText.text = "Last win";
            _betBackground.color = new Color(1, 1, 1, 0);
            _betBackground.DOFade(1, .5f).SetEase(Ease.InOutFlash).SetLoops(6, LoopType.Yoyo);
        }
    }
}
