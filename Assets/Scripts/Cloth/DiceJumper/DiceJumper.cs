using System.Collections;
using UnityEngine;
using DG.Tweening;
using JV.Utils;

namespace Playmex.Cloth.Dice
{
    public class DiceJumper : MonoBehaviour
    {
        [SerializeField] private DiceContainer _diceContainer;
        [SerializeField] private Transform jumperBase;
        [SerializeField, Space(5)] private Light _spotLight;

        private IObjectActivation _OnActivation;
        public DiceContainer diceContainer => _diceContainer; 

        private void Start()
        {
            _OnActivation = GetComponent<IObjectActivation>();

        }
        public void Show(bool show)
        {
            _OnActivation.SetActive(show);
            _spotLight.intensity = show ? 2 : 5;
            if (!show)
            {
                _diceContainer.StopRollDice();
                _diceContainer.UnloadDice();

                return;
            }
        }
        public void JumpAnimation(float time, int jumps)
        {
            StartCoroutine(JumpAnimationCoroutine(time, jumps));
        }
        public IEnumerator JumpAnimationCoroutine(float time, int jumps)
        {
            _diceContainer.RollDice();
            jumperBase.DOPunchPosition(Vector3.up * 0.05f, time / jumps, 1, 0.5f).SetEase(Ease.OutBack).SetLoops(jumps, LoopType.Restart);
            yield return new WaitForSeconds(time);
            _diceContainer.StopRollDice();
        }
    }
}
