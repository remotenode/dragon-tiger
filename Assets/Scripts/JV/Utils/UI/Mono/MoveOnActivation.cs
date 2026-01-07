using UnityEngine;

namespace JV.Utils.UI
{
    public class MoveOnActivation : MonoBehaviour, IUIActivation
    {
        public Vector2 origin = Vector2.zero;
        public Vector2 destination = new Vector2(0, -270);
        private IUITranslation _translation;

        public void Init()
        {
            _translation = GetComponent<IUITranslation>();
            _translation.rectTransform = GetComponent<RectTransform>();
        }
        public void SetActive(bool activate)
        {
            _translation.Translate(activate ? destination : origin);
        }
    }
}
