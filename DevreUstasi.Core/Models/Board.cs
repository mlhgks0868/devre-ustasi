namespace DevreUstasi.Core.Models
{
    public class Board
    {
        private readonly Tile[,] _tiles;
        public int Width { get; }
        public int Height { get; }

        public Board(int width, int height)
        {
            Width = width;
            Height = height;
            _tiles = new Tile[width, height];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    _tiles[x, y] = new Tile(TileType.Empty);
        }

        public bool InBounds(int x, int y) =>
            x >= 0 && y >= 0 && x < Width && y < Height;

        public Tile this[int x, int y]
        {
            get { return _tiles[x, y]; }
            set { _tiles[x, y] = value; }
        }

        public static Board FromLevel(LevelDefinition level)
        {
            var board = new Board(level.Width, level.Height);
            foreach (var p in level.Tiles)
                if (board.InBounds(p.X, p.Y))
                    board[p.X, p.Y] = new Tile(p.Type, p.Rotation, p.IsFixed);
            return board;
        }
    }
}