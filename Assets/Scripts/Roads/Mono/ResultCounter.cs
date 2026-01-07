using TMPro;
using UnityEngine;

namespace Playmex.Game.Roads
{
    public class ResultCounter : MonoBehaviour
    {
        private int _count;
        public TMP_Text resultText;

        private void Awake()
        {
            if (resultText == null)
                resultText = GetComponentInChildren<TMP_Text>();
        }
        public void Add()
        {
            _count++;
            resultText.text = _count.ToString("00");
        }
    }
}