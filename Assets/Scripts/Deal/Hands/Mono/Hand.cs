using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using DG.Tweening;

namespace Playmex.Cards.Deal
{
    public class Hand : MonoBehaviour
    {
        [SerializeField] protected Vector3 cardShift = new Vector3(0.5f, 0, 0);
        [SerializeField] protected Vector3 thirdCardOffset = new Vector3(0, 0, 0);

        protected int _score = 0;
        protected int _visualScore = 0;
        protected int _cardsCount = 0;
        protected List<Card> _cards;
        protected Vector3 _nextPosition = Vector3.zero;
        public int score => _score;
        private IScoreView _handVisuals;
        public IScoreView handVisuals => _handVisuals;

        private void Start()
        {
            _cards = new List<Card>();
            _handVisuals = GetComponent<IScoreView>();
        }
        public Card GetCard(int index = 0) => _cards[index];
        public void ResetScore()
        {
            _score = 0;
            _visualScore = 0;
            _handVisuals.ResetScoreView();
        }
        public void AddCard(Card card)
        {
            card.transform.SetParent(transform);
            _cardsCount++;
            if (_cardsCount > 2)
                card.orientation = Orientation.Horizontal;

            SetupPosition(card);
        }
        public IEnumerator RevealCards(float wait)
        {
            foreach (var card in _cards)
            {
                card.Reveal(AddScore);
                yield return new WaitForSeconds(wait);
            }
        }
        public bool IsNaturalStand()
        {
            return _score is 8 or 9;
        }
        public void ResetHand()
        {
            ResetScore();
            _cardsCount = 0;
            _nextPosition = Vector3.zero;
            _cards.Clear();
        }

        private void SetupPosition(Card card)
        {
            card.transform.DOLocalMove(_nextPosition, .3f).SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    _cards.Add(card);
                    // card.Reveal(AddScore);
                });

            _nextPosition += cardShift;
        }
        private void AddScore(string value)
        {
            _handVisuals.UpdateScoreView(value);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            var pos = transform.position;
            var size = new Vector3(.8f, 0, 1.2f);

            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(pos, size);
        }
#endif
    }
}
