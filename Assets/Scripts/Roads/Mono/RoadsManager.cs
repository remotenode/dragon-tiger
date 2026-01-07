using System;
using UnityEngine;
using Playmex.Game.Data;

namespace Playmex.Game.Roads
{
    public enum StreakType
    {
        None,
        PingPong,
        OneLoungeTwoBedrooms,
        Connected,
        Long,
    }

    public class RoadsManager : MonoBehaviour
    {
        [SerializeField] private BigRoad _bigRoad;
        [SerializeField] private BigEyeRoad _bigEyeRoad;
        [SerializeField] private SmallRoad _smallRoad;
        [SerializeField] private CockroachRoad _cockroachRoad;
        [SerializeField] private HistoryRoad _historyRoad;

        [Space(10)] public ResultCounter _roundCounter;
        public ResultCounter _playerCounter;
        public ResultCounter _bankerCounter;
        public ResultCounter _tieCounter;
        public ResultCounter _superSixCounter;
        public ResultCounter _playerPairCounter;
        public ResultCounter _bankerPairCounter;

        public void AddResult(int flag)
        {
            UpdateRoads(new GameResult((ResultFlag)flag));
        }

        public void UpdateRoads(GameResult result)
        {
            UpdateCounters(result);

            _bigRoad.AddResult(result);
            _historyRoad.AddResult(result);

            if (result.Holds(ResultFlag.Tie))
                return;

            if (_bigRoad.streakContinues)
            {
                var bigEyeStreakType = GetContinueStreakTypeOnOffsetColumn(-1);
                var smallStreakType = GetContinueStreakTypeOnOffsetColumn(-2);
                var cockroachStreakType = GetContinueStreakTypeOnOffsetColumn(-3);

                _bigEyeRoad.SetStreack(bigEyeStreakType);
                _smallRoad.SetStreack(smallStreakType);
                _cockroachRoad.SetStreack(cockroachStreakType);
            }
            else
            {
                if (_bigRoad.onPingPong)
                {
                    _bigEyeRoad.SetStreack(StreakType.PingPong);
                    _smallRoad.SetStreack(StreakType.PingPong);
                    _cockroachRoad.SetStreack(StreakType.PingPong);
                    return;
                }

                var bigEyeStreakType = GetStartedStreakTypeOnOffsetColumn(-1, -2);
                var smallStreakType = GetStartedStreakTypeOnOffsetColumn(-1, -3);
                var cockroachStreakType = GetStartedStreakTypeOnOffsetColumn(-1, -4);

                _bigEyeRoad.SetStreack(bigEyeStreakType);
                _smallRoad.SetStreack(smallStreakType);
                _cockroachRoad.SetStreack(cockroachStreakType);
            }
        }

        private void UpdateCounters(GameResult res)
        {
            _roundCounter.Add();
            switch (res.GetRoundResult())
            {
                case RoundResult.Blue:
                    _playerCounter.Add();
                    break;

                case RoundResult.Red:
                    _bankerCounter.Add();
                    break;

                case RoundResult.Green:
                    _tieCounter.Add();
                    break;
                case RoundResult.None:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (res.IsPerfectPair())
                _playerPairCounter.Add();
        }

        private StreakType GetContinueStreakTypeOnOffsetColumn(int offset)
        {
            var currentColumn = _bigRoad.GetCurrentColumn();
            var offsetColumn = _bigRoad.GetOffsetColumn(offset);

            if (offsetColumn == null)
                return StreakType.None;

            Debug.Log($"{offsetColumn.parent.name} Continue streak passes");
            var currentDepth = 0;
            var offsetDepth = 0;

            for (var i = 0; i < _bigRoad.height; i++)
            {
                if (currentColumn.GetChild(i).GetComponent<RoadTile>().IsMarked())
                    currentDepth++;
                if (offsetColumn.GetChild(i).GetComponent<RoadTile>().IsMarked())
                    offsetDepth++;
            }

            return (offsetDepth - currentDepth) switch
            {
                >= 0 => StreakType.Connected,
                -1 => StreakType.OneLoungeTwoBedrooms,
                < -1 => StreakType.Long,
            };
        }

        private StreakType GetStartedStreakTypeOnOffsetColumn(int col1, int col2)
        {
            var col1Transform = _bigRoad.GetOffsetColumn(col1);
            var col2Transform = _bigRoad.GetOffsetColumn(col2);

            if (col2Transform == null || col1Transform == null)
                return StreakType.None;
            var col1Depth = 0;
            var col2Depth = 0;

            for (var i = 0; i < _bigRoad.height; i++)
            {
                if (col1Transform.GetChild(i).GetComponent<RoadTile>().IsMarked())
                    col1Depth++;
                if (col2Transform.GetChild(i).GetComponent<RoadTile>().IsMarked())
                    col2Depth++;
            }

            return col1Depth == col2Depth ? StreakType.Connected : StreakType.OneLoungeTwoBedrooms;
        }
    }
}