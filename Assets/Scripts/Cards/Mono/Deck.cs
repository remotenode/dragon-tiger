using UnityEngine;
using System.Collections.Generic;

namespace Playmex.Cards
{
    public class Deck : MonoBehaviour
    {
        [SerializeField, Range(1, 6)] private int deckCount = 6;

        private List<int> _cards;
        private Queue<int> _cardsQueue;
        private ICardsShuffle _cardsShuffler;
        private bool _isActive = false;

        private void Awake()
        {
            _cardsShuffler = GetComponent<ICardsShuffle>();
        }

        public void Build()
        {
            if (_isActive)
                return;

            _cards = new List<int>(52 * deckCount);

            for (var i = 0; i < deckCount; i++)
                AddDeck();

            Shuffle();
        }

        public int GetCard()
        {
            if (_cardsQueue.Count == 0)
                return -1;

            var card = _cardsQueue.Dequeue();
            _cardsQueue.Enqueue(card);

            return card;
        }

        private void AddDeck()
        {
            Suit[] suits = (Suit[])System.Enum.GetValues(typeof(Suit));
            Rank[] ranks = (Rank[])System.Enum.GetValues(typeof(Rank));

            foreach (Suit suit in suits)
            foreach (Rank rank in ranks)
                _cards.Add((int)suit | (int)rank);
        }

        public void Shuffle()
        {
            _cardsShuffler.Shuffle(_cards);
            _cardsQueue = new Queue<int>(_cards);
            _isActive = true;
        }
    }
}