using UnityEngine;
using Playmex.Game.Data;
using System.Collections;

namespace Playmex.Game.Roads
{
    public class RoadTile : MonoBehaviour
    {
        private ushort _result;
        public ushort storedResult => _result;
        public ResultFlag resultFlag => (ResultFlag)_result;
        public bool isDragon = false;

        public bool IsEmpty() => _result == 0;
        public bool IsMarked() => (_result & 0b11) != 0;
        public bool Contains(ResultFlag flag) => (_result & (ushort)flag) != 0;

        public void ResetResult() => _result = 0;
        public void UpdateResult(GameResult res)
        {
            _result |= res.result;
        }
        public IEnumerator ClearTile()
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            yield return null;
        }
        public void ResetTile()
        {
            _result = 0;
            StartCoroutine(ClearTile());
        }
    }
}
