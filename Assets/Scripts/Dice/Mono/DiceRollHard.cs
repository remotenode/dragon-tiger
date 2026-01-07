using UnityEngine;

namespace Playmex.Dice
{
    public class DiceRollHard : MonoBehaviour, IDiceRoll
    {
        public int[] roll;
        public int[] GetRoll() => roll;
    }
}