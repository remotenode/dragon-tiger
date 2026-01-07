using System.Collections;
using System.Collections.Generic;
using Playmex.Cards;
using Playmex.Cards.Deal;
using Playmex.Game.Data;
using UnityEngine;

namespace Game.Scripts.Cards.Mono
{
    public enum DealMode { Dragon, Tiger }
    public class CardDealer : MonoBehaviour
    {
        [SerializeField] protected Deck _deck;
        [SerializeField] protected Transform _drawTransform;
        [SerializeField] protected Transform _discardTransform;
        [SerializeField] protected List<Card> _tableCards;

        [Space(10)]
        [SerializeField] private Hand _playerHand;
        [SerializeField] private Hand _bankerHand;

        private IDealDragon _dragonCardProvider;
        private IDealTiger _tigerCardProvider;

        private void Awake()
        {
            _dragonCardProvider = GetComponent<IDealDragon>();
            _tigerCardProvider = GetComponent<IDealTiger>();
        }
        private void Start()
        {
            _deck.Build();
        }

        public GameResult BuildResult()
        {
            return new GameResult(_playerHand.GetCard().rank, _bankerHand.GetCard().rank, _playerHand.GetCard().suit == _bankerHand.GetCard().suit);
        }
        public IEnumerator RevealCards(float wait)
        {

            yield return _playerHand.RevealCards(wait);
            yield return _bankerHand.RevealCards(wait);
        }
        public IEnumerator ResetHands()
        {
            foreach (var card in _tableCards)
            {
                card.Discard(_discardTransform);
                yield return new WaitForSeconds(0.1f);
            }
            _tableCards.Clear();
            _playerHand.ResetHand();
            _bankerHand.ResetHand();
        }
        public void Deal(DealMode mode, CardData data = null)
        {
            if (mode == DealMode.Dragon)
            {
                var card = _dragonCardProvider.Deal(data?.hashedValue ?? _deck.GetCard());
                _tableCards.Add(card);
                card.Draw(_drawTransform, () =>
                {
                    _playerHand.AddCard(card);
                });
            }
            else
            {
                var card = _tigerCardProvider.Deal(data?.hashedValue ?? _deck.GetCard());
                _tableCards.Add(card);
                card.Draw(_drawTransform, () =>
                {
                    _bankerHand.AddCard(card);
                });
            }
        }
    }
}