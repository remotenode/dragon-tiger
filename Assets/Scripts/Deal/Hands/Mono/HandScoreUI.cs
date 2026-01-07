using UnityEngine;
using TMPro;
using DG.Tweening;

namespace Playmex.Cards.Deal
{
    public class HandScoreUI : MonoBehaviour, IScoreView
    {
        [SerializeField] private GameObject scorePanel;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private GameObject outcomePanel;
        [SerializeField] private TMP_Text outcomeText;
        [SerializeField] private Color idleColor = Color.black;
        [SerializeField] private Color winColor = Color.yellow;
        private bool _isscorePanelNotNull;
        private bool _isoutcomePanelNotNull;
        private SpriteRenderer _spriteRenderer;


        private void Start()
        {
            _spriteRenderer = scorePanel.GetComponent<SpriteRenderer>();
            _isoutcomePanelNotNull = outcomePanel != null;
            _isscorePanelNotNull = scorePanel != null;

            if (scorePanel != null)
                scorePanel.SetActive(false);
            if (outcomePanel == null) return;
            outcomePanel.SetActive(false);
            outcomePanel.GetComponent<SpriteRenderer>().color = winColor;
        }

        public void ResetScoreView()
        {
            _spriteRenderer.color = idleColor;
            scorePanel.SetActive(false);

            outcomePanel.SetActive(false);
        }

        public void UpdateScoreView(string score)
        {
            scorePanel.SetActive(true);


            scoreText.text = score;
        }

        public void SetOutcome(string outcome)
        {
            outcomePanel.SetActive(true);

            outcomeText.text = outcome;
        }

        public void Win()
        {
            if (scorePanel != null)
                scorePanel.GetComponent<SpriteRenderer>().color = winColor;
            // WinSequence();
        }

        private void WinSequence()
        {
            Sequence sq = DOTween.Sequence();
            var localPosition = transform.localPosition;
            sq
                .Append(transform.DOLocalMoveY(localPosition.y + 0.3f, .5f)).SetEase(Ease.InOutSine)
                .Append(transform.DOLocalMoveY(localPosition.y, .5f)).SetDelay(.3f).SetEase(Ease.OutSine);
        }
    }
}