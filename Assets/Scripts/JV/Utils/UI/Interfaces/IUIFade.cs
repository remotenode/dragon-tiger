using UnityEngine;

namespace JV.Utils.UI
{
    public interface IUIFade
    {
        public CanvasGroup canvasGroup { get; set; }
        void Fade(float value);
    }
}
