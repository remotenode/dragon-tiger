using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Playmex.History.Roll
{
    public class Tile : MonoBehaviour
    {
        public Image circle;
        public Image background;

        public void SetBackgroundColor(Color color)
        {
            background.color = color;
        }
        public void SetResultColor(Color color)
        {
            circle.color = color;
        }
    }
}