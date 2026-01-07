using TMPro;
using UnityEngine;

namespace Playmex.Cloth
{
    public class PercentageDial : MonoBehaviour
    {
        public TMP_Text textPercentage;
        public SpriteRenderer dial;

        [SerializeField] private Sprite[] dialSprites;

        public void SetPercentage(float percentage)
        {
            textPercentage.text = $"{percentage * 100:0}%";

            var index = Mathf.CeilToInt(percentage * dialSprites.Length) - 1;
            index = Mathf.Clamp(index, 0, dialSprites.Length - 1);
            dial.sprite = percentage == 0 ? null : dialSprites[index];
        }
    }
}