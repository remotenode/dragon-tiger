using UnityEngine;
using Playmex.Game.Data;

namespace Playmex.History.Roll
{
    public class RollHistory : MonoBehaviour
    {
        [SerializeField] private GameObject _rollHistoryItemPrefab;
        [SerializeField] private HistoryColors _historyColors;
        [SerializeField] private Transform _historyContent;

        public void DrawRoll(GameResult result)
        {
            GameObject rollHistoryItem = Instantiate(_rollHistoryItemPrefab, _historyContent);
            RollColumn column = rollHistoryItem.GetComponent<RollColumn>();
            column.SetResult(result, _historyColors);
        }
    }
}
