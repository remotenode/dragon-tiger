using UnityEngine;
using UnityEngine.UI;
using JV.Utils.UI;

namespace Playmex.UI
{

    public class OutcomePanelAnimation : MonoBehaviour, IUIActivation
    {
        public Vector2 origin = Vector2.zero;
        public Vector2 destination = new Vector2(0, -270);  
        private IUITranslation _translation;
        private IUIFade _fade;

        public void Init()
        {
            _translation = GetComponent<IUITranslation>();
            _fade = GetComponent<IUIFade>();
            _translation.rectTransform = GetComponent<RectTransform>();
            _fade.canvasGroup = GetComponent<CanvasGroup>();
        }
        public void SetActive(bool activate)
        {
            Vector2 position = activate ? destination : origin;
            _translation.Translate(position);
            _fade.Fade(activate ? 1 : 0);
        }
    }
}