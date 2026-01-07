using UnityEngine;

namespace JV.Utils.UI
{
    public interface IUITranslation
    {
        public RectTransform rectTransform { get; set; }
        void Translate(Vector2 position);
    }
}
