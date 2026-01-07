using Playmex.Cards;

namespace Playmex.Game.Data
{
    public enum RoundResult
    {
        None = -1,
        Blue,
        Red,
        Green
    }

    public enum ResultFlag : ushort
    {
        None = 0,
        Dragon = 1,
        Tiger = 2,
        Tie = 4,
        PerfectPair = 8
    }

    public class GameResult
    {
        private ushort _value = 0;

        public ushort result
        {
            get => _value;
            set { _value |= value; }
        }

        public bool IsPerfectPair() => (_value & (ushort)ResultFlag.PerfectPair) != 0;
        public bool Holds(ResultFlag flag) => (_value & (ushort)flag) != 0;
        public ResultFlag GetResultFlag() => (ResultFlag)_value;
        public bool IsEqualResult(ushort other, ushort mask = 0b11) => (_value & mask) == (other & mask);
        public bool IsEqualResult(GameResult other, ushort mask = 0b11) => IsEqualResult(other.result, mask);
        public bool IsNull() => _value == 0;

        public override string ToString()
        {
            string value = "";
            if (Holds(ResultFlag.Dragon))
                value += "Dragon | ";
            if (Holds(ResultFlag.Tiger))
                value += "Tiger | ";
            if (Holds(ResultFlag.Tie))
                value += "Tie | ";
            if (IsPerfectPair())
                value += "Perfect Pair | ";
            return value;
        }

        public RoundResult GetRoundResult()
        {
            if (Holds(ResultFlag.Tie))
                return RoundResult.Green;

            if (Holds(ResultFlag.Dragon))
                return RoundResult.Blue;

            return Holds(ResultFlag.Tiger) ? RoundResult.Red : RoundResult.None;
        }

        public GameResult(Rank dragonRank, Rank tigerRank, bool sameSuit)
        {
            bool isTie = (dragonRank == tigerRank);
            bool isDragonWin = !isTie && dragonRank > tigerRank;
            bool isTigerWin = !isTie && !isDragonWin;

            _value |= (ushort)(isDragonWin ? ResultFlag.Dragon : 0);
            _value |= (ushort)(isTigerWin ? ResultFlag.Tiger : 0);
            _value |= (ushort)(isTie ? ResultFlag.Tie : 0);
            _value |= (ushort)(sameSuit & isTie ? ResultFlag.PerfectPair : 0);
        }

        public GameResult(ushort value)
        {
            _value = value;
        }

        public GameResult(ResultFlag flag)
        {
            _value = (ushort)flag;
        }
    }
}