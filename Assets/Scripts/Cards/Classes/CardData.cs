using UnityEngine;

namespace Playmex.Cards
{
    public enum Suit
    {
        Diamonds = 16,
        Clubs = 32,
        Hearts = 64,
        Spades = 128
    }

    public enum Rank
    {
        Ace = 1,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack,
        Queen,
        King
    }

    [System.Serializable]
    public class CardData
    {
        public Rank rank { get; }

        public Suit suit { get; }

        public string name => $"{rank} of {suit}";
        public int hashedValue => (int)suit | (int)rank;

        public string signature
        {
            get { return rank < Rank.Jack ? ((int)rank).ToString("0") : rank.ToString().ToCharArray()[0].ToString(); }
        }

        public CardData(Suit suit, Rank rank)
        {
            this.suit = suit;
            this.rank = rank;
        }

        public CardData(int suit, int rank)
        {
            this.suit = (Suit)suit;
            this.rank = (Rank)(int)(Mathf.Pow(2, rank + 4));
        }

        public CardData(int cardValue)
        {
            suit = (Suit)(cardValue & 0b11110000);
            rank = (Rank)(cardValue & 0b00001111);
        }

        public int GetValue()
        {
            if (rank < Rank.Ten)
                return (int)rank;

            return 0;
        }

        public int GetSuitValue()
        {
            return suit switch
            {
                Suit.Diamonds => 0,
                Suit.Clubs => 1,
                Suit.Hearts => 2,
                Suit.Spades => 3,
                _ => -1
            };
        }

        public string GetAssetName()
        {
            return rank.ToString().ToLower() + suit.ToString().ToLower();
        }

        public Mesh GetMesh()
        {
            string meshName = GetAssetName();
            return Resources.Load<Mesh>(("Cards/" + meshName));
        }
    }
}