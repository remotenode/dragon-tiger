using System.Collections.Generic;
using UnityEngine;

namespace Playmex.Cards
{
    public class CardPool : MonoBehaviour
    {
        private static CardPool _;
        [SerializeField] private List<GameObject> _pool;

        private void Awake()
        {
            if (_ != null)
            {
                Destroy(this.gameObject);
                return;
            }
            _ = this;
        }
        public static Card GetCard(CardData cardData)
        {
            GameObject cardObj = _._pool[0];
            _._pool.RemoveAt(0);

            cardObj.SetActive(true);

            Card card = cardObj.GetComponent<Card>();

            if (card == null)
                return null;

            card.SetCardData(cardData);
            return card;
        }
        public static void ReturnCard(Card card)
        {
            // Debug.Log($"Returning card {card.name}");
            card.transform.SetParent(_.transform);
            _._pool.Add(card.gameObject);
            card.gameObject.SetActive(false);
        }

    }
}