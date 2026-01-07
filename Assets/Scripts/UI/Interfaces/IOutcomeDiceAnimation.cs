using Playmex.Game.Data;

namespace Playmex.UI
{
    public interface IOutcomeDiceAnimation
    {
        void StartAnimation(GameResult result);
        void ResetAnimation();
    }
}