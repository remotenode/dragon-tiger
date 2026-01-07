using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Playmex.Cards
{
    public class FisherYatesShuffle : MonoBehaviour, ICardsShuffle
    {
        public void Shuffle(List<int> cards)
        {
            int temp;
            int randomIndex;
            
            for (int i = 0; i < cards.Count; i++)
            {
                randomIndex = Random.Range(i, cards.Count);
                temp = cards[i];
                cards[i] = cards[randomIndex];
                cards[randomIndex] = temp;
            }
        }
    }
}