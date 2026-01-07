using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Playmex.UI
{
    public class VisualSelectedChip : MonoBehaviour
    {
        public Image chipImage;
        public TextMeshProUGUI chipValueText;

        public void ChangeSprite(Sprite sprite)
        {
            chipImage.sprite = sprite;
        }
        public void ChangeText(string value)
        {
            chipValueText.text = value;
        }
    }
}