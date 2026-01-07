using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Playmex.Dice
{
    public class DiceRollDebugMode : MonoBehaviour, IDiceRoll
    {
        [SerializeField] private bool _isDebugActive = false;
        public TMP_Text debugText;
        [Space(5)]
        public TMP_InputField inputField_0;
        public TMP_InputField inputField_1;
        public TMP_InputField inputField_2;
        public bool isDebugActive
        {
            get => _isDebugActive; set
            {
                _isDebugActive = value;
                debugText.text = value ? "Debug Mode Enabled\nTurn off for random mode" : "Debug Mode Disabled\nTurn on for debug mode";
            }
        }
        public int[] GetRoll()
        {
            if (_isDebugActive)
                return GetInputValues();

            return GetRandomValues();
        }
        private int[] GetRandomValues() => new int[3] { Random.Range(1, 7), Random.Range(1, 7), Random.Range(1, 7) };
        private int[] GetInputValues()
        {
            int[] values = new int[3];
            inputField_0.text = inputField_0.text == "" ? "1" : inputField_0.text;
            inputField_1.text = inputField_1.text == "" ? "1" : inputField_1.text;
            inputField_2.text = inputField_2.text == "" ? "1" : inputField_2.text;

            values[0] = int.Parse(inputField_0.text);
            values[1] = int.Parse(inputField_1.text);
            values[2] = int.Parse(inputField_2.text);

            values[0] = values[0] > 6 ? 6 : values[0];
            values[0] = values[0] < 1 ? 1 : values[0];

            values[1] = values[1] > 6 ? 6 : values[1];
            values[1] = values[1] < 1 ? 1 : values[1];

            values[2] = values[2] > 6 ? 6 : values[2];
            values[2] = values[2] < 1 ? 1 : values[2];

            inputField_0.text = values[0].ToString();
            inputField_1.text = values[1].ToString();
            inputField_2.text = values[2].ToString();

            return values;
        }
    }
}
