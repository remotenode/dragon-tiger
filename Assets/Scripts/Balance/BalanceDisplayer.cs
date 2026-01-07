using UnityEngine;
using TMPro;
using DG.Tweening;

namespace Playmex.Balance
{
    public class BalanceDisplayer : MonoBehaviour
    {
        [SerializeField] private TMP_Text _balanceText;
        private float current = 0;
        public bool enableAnimation = true;
        public float animationTime = 0.5f;
        public Ease animationEase = Ease.InOutSine;

        public void ChangeText(float balance)
        {
            if (enableAnimation)
                DOTween.To(() => current, x => current = x, balance, animationTime).SetEase(animationEase)
                .OnUpdate(() => _balanceText.text = current.ToString("C0"));
            else
                _balanceText.text = balance.ToString("C0");
        }
    }
}