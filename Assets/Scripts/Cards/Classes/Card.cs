using UnityEngine;
using DG.Tweening;

namespace Playmex.Cards
{
    public enum CardState
    {
        Hidden,
        Revealed
    }

    public enum Orientation
    {
        Vertical,
        Horizontal
    }

    public class Card : MonoBehaviour
    {
        private CardData _data;
        [SerializeField] private CardState _state = CardState.Hidden;
        [SerializeField] private Orientation _orientation = Orientation.Vertical;

        public Rank rank => _data.rank;
        public Suit suit => _data.suit;
        public int hash => _data.hashedValue;

        public CardState state
        {
            get => _state;
            set
            {
                _state = value;
                OnChangeState();
            }
        }

        public Orientation orientation
        {
            get => _orientation;
            set
            {
                _orientation = value;
                OnChangeOrientation();
            }
        }

        public int GetValue() => _data.GetValue();
        public string GetSignature() => _data.signature;
        public string GetName() => _data.name;

        private MeshRenderer _renderCard;
        private MaterialPropertyBlock _mbp;
        public MaterialPropertyBlock materialPropiertyBlock => _mbp ?? (_mbp = new MaterialPropertyBlock());

        private static readonly int shPropTexture_ST = Shader.PropertyToID("_MainTex_ST");
        public static readonly Vector3 HiddenVerticalOrientation = new Vector3(0, 0, 180);
        public static readonly Vector3 HiddenHorizontalOrientation = new Vector3(0, 90, 180);
        public static readonly Vector3 VerticalOrientation = new Vector3(0, 0, 0);
        public static readonly Vector3 HorizontalOrientation = new Vector3(0, 90, 0);

        private void Start()
        {
            _renderCard = GetComponentInChildren<MeshRenderer>();
        }

        private void OnChangeOrientation()
        {
            if (_orientation == Orientation.Vertical)
            {
                transform.DORotate(_state == CardState.Revealed ? VerticalOrientation : HiddenVerticalOrientation, .3f)
                    .SetEase(Ease.OutSine);
            }
            else if (_orientation == Orientation.Horizontal)
            {
                transform.DORotate(_state == CardState.Revealed ? HorizontalOrientation : HiddenHorizontalOrientation,
                    .3f).SetEase(Ease.OutSine);
            }
        }

        private void OnChangeState()
        {
            if (_state == CardState.Hidden)
            {
                transform.DORotate(
                        _orientation == Orientation.Vertical ? HiddenVerticalOrientation : HiddenHorizontalOrientation,
                        .3f)
                    .SetEase(Ease.OutSine);
            }
            else if (_state == CardState.Revealed)
            {
                transform.DORotate(_orientation == Orientation.Vertical ? VerticalOrientation : HorizontalOrientation,
                    .3f).SetEase(Ease.OutSine);
            }
        }

        public bool CheckPair(Card card) => _data.rank == card.rank;
        public bool CheckPerfectPair(Card card) => _data.hashedValue == card.hash;

        public void SetCardData(CardData data)
        {
            _data = data;
            MeshRenderer meshRnd = GetComponentInChildren<MeshRenderer>();
            materialPropiertyBlock.SetVector(shPropTexture_ST, new Vector4(1, 1, GetCardXOffset(), GetCardYOffset()));
            meshRnd.SetPropertyBlock(materialPropiertyBlock);
        }

        public void Draw(Transform drawTransform, TweenCallback callback = null)
        {
            transform.position = drawTransform.position;
            transform.rotation = drawTransform.rotation;

            var sq = DOTween.Sequence();
            sq
                .Append(transform.DOMove(drawTransform.GetChild(0).position, .3f).SetEase(Ease.OutQuart))
                .Join(transform.DORotateQuaternion(Quaternion.Euler(0, 0, -180), .3f).SetEase(Ease.OutQuart))
                .OnComplete(callback);
        }

        public void Reveal(TweenCallback<string> revealCallback = null)
        {
            if (_state == CardState.Revealed)
                return;

            state = CardState.Revealed;

            transform.DOJump(transform.position, .5f, 1, .3f).SetEase(Ease.OutQuad)
                .OnComplete(() => { revealCallback?.Invoke(GetSignature()); });
        }

        public void Discard(Transform discardTransform)
        {
            state = CardState.Hidden;
            transform.DOComplete();
            orientation = Orientation.Vertical;
            transform.DOMove(discardTransform.position, .5f)
                .OnComplete(() =>
                {
                    _orientation = Orientation.Vertical;
                    CardPool.ReturnCard(this);
                });
        }

        private float GetCardXOffset() => Constants.CARDS_UV_XOFFSET * (13 - (int)_data.rank);
        private float GetCardYOffset() => Constants.CARDS_UV_YOFFSET * _data.GetSuitValue();
    }
}