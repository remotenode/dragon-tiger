using System.Collections;

namespace Playmex.Game.Roads
{
    public interface IDrawResult
    {
        IEnumerator DrawOn(RoadTile result);        
    }
}