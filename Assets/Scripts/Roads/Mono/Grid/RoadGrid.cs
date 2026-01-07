namespace Playmex.Game.Roads
{
    public class RoadGrid
    {
        private int _width;
        private int _height;
        private int _x;
        private int _y;
        public int Width => _width;
        public int Height => _height;
        public int x => _x;
        public int y => _y;
        public int[] point => new int[] { _x, _y };

        public RoadGrid(int width, int height)
        {
            _width = width;
            _height = height;
            _x = 0;
            _y = 0;
        }
        public bool Translate(int x, int y) => Move(_x + x, _y + y);
        public bool Move(int x, int y)
        {
            if (IsOutOfRange(x, y))
                return false;

            _x = x;
            _y = y;
            return true;
        }
        public void Reset()
        {
            _x = 0;
            _y = 0;
        }
        public void ResetY() => _y = 0;
        public void ResetX() => _x = 0;
        public bool IsOutOfRange() => IsOutOfRange(_x, _y);
        public bool IsOutOfRange(int x, int y)
        {
            return x < 0 || x >= _width || y < 0 || y >= _height;
        }
    }
}