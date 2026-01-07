using UnityEngine;

namespace Playmex.Cloth.Chips
{
    public class ChipStack : MonoBehaviour
    {
        private float _value;

        public float value
        {
            get => _value;
        }

        public int chipsCount
        {
            get => transform.childCount;
        }

        private IChipstackWinAnimation _winAnimation;
        private IChipstackLoseAnimation _loseAnimation;
        private Vector3 _initialLocalPosition;

        private void Awake()
        {
            _winAnimation = GetComponent<IChipstackWinAnimation>();
            _loseAnimation = GetComponent<IChipstackLoseAnimation>();
            _initialLocalPosition = transform.localPosition;
        }

        public void Reset()
        {
            _value = 0;
            ClearStack();
            transform.localPosition = _initialLocalPosition;
        }

        public void AddValue(float value)
        {
            _value += value;

            if (_value < 0)
                _value = 0;
        }

        public void SetValue(float value)
        {
            _value = value;
        }

        public void ClearStack()
        {
            if (transform.childCount == 0)
                return;
            foreach (Transform child in transform)
            {
                if (child == null)
                    continue;

                Destroy(child.gameObject);
            }
        }

        public void Collect()
        {
            _winAnimation?.Move(transform, Reset);
        }

        public void WinAnimation()
        {
            StartCoroutine(_winAnimation?.Play(this.transform));
        }

        public void LoseAnimation()
        {
            StartCoroutine(_loseAnimation?.Play(this.transform, Reset));
        }
    }
}