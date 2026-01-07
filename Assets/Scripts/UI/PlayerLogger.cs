using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Playmex.UI
{
    public class PlayerLogger : MonoBehaviour
    {
        [SerializeField] RectTransform _container;
        [SerializeField] GameObject _logPrefab;

        [Header("Animation")]
        [Tooltip("How long it takes to move the log to the top per component")]
        [SerializeField] float _duration = 5f;

        public void TestLog()
        {
            string[] logs = {
                "$ 30.30 Sabo",
                "$ 25.00 Liza_Nia22",
                "$ 23.60 Kubo234&",
                "$ 14.00 LunariaM",
                "$ 4.60 Mina_1995",
                };

            Log(logs.Length, 97.5f, 0, logs);
        }

        public void Log(int totalPlayers, double winnings, int playerIndex, string[] log)
        {
            foreach (Transform child in _container)
            {
                Destroy(child.gameObject);
            }

            BuildLabel(totalPlayers, winnings);

            for (int i = 0; i < log.Length; i++)
            {
                string item = log[i];
                var go = Instantiate(_logPrefab, _container);
                Text text = go.GetComponent<Text>();
                text.text = item;
                if (i == playerIndex){
                    text.fontSize += 5;
                    text.fontStyle = FontStyle.Bold;
                }
            }

            StartCoroutine(FloatingAnimation());
        }

        public IEnumerator FloatingAnimation()
        {   
            _container.anchoredPosition = new Vector2(0, 0);
            yield return null;

            float height = _container.rect.height + GetComponent<RectTransform>().rect.height;
            _container.DOAnchorPosY(height, _duration).SetEase(Ease.Linear);
        }

        private void BuildLabel(int totalPlayers, double winnings)
        {
            GameObject go = Instantiate(_logPrefab, _container);
            Text text = go.GetComponent<Text>();
            text.text = $"{totalPlayers} Players Won <color=yellow>{winnings.ToString("C2")}</color>";
        }
    }
}