using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Playmex.Game.Data;
using System.Collections.Generic;

namespace Playmex.UI
{
    public class OutcomeDiceAnimation : MonoBehaviour, IOutcomeDiceAnimation
    {
        public List<Image> diceImages;

        public void ResetAnimation()
        {
            throw new System.NotImplementedException();
        }

        public void StartAnimation(GameResult result)
        {
            foreach (var diceImage in diceImages)
            {
                // To do: add animation
            }
        }
    }
}
