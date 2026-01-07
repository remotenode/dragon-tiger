using UnityEngine;

namespace Playmex.Dice
{
    public class DiceRollUnityRGN : MonoBehaviour, IDiceRoll
    {
        public int[] GetRoll()
        {
            int[] roll = new int[3] { Random.Range(1, 7), Random.Range(1, 7), Random.Range(1, 7) };
            return roll;
        }
    }
}