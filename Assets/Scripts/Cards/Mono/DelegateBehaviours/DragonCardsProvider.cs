using UnityEngine;
using Playmex.Cards.Deal;

namespace Playmex.Cards
{
    public class DragonCardsProvider : MonoBehaviour, IDealDragon
    {
        public Card Deal(int hashedCard)
        {
            Card card = CardPool.GetCard(new CardData(hashedCard));
            return card;
        }
    }
}