namespace DevreUstasi.Core.Models
{
    public class Tile
    {
        public TileType Type { get; }
        public int Rotation { get; private set; } // 0,1,2,3 = 0°,90°,180°,270°
        public bool IsFixed { get; }              // Sabit parçalar dönmez
        public bool IsPowered { get; set; }       // Akım buraya ulaştı mı?

        public Tile(TileType type, int rotation = 0, bool isFixed = false)
        {
            Type = type;
            Rotation = ((rotation % 4) + 4) % 4;
            IsFixed = isFixed
                || type == TileType.Empty
                || type == TileType.Battery
                || type == TileType.Lamp
                || type == TileType.ShortCircuit;
        }

        // Döndürülmemiş (0°) haldeki bağlantılar
        private Direction BaseConnections
        {
            get
            {
                switch (Type)
                {
                    case TileType.Straight: return Direction.Up | Direction.Down;
                    case TileType.Corner: return Direction.Up | Direction.Right;
                    case TileType.TJunction: return Direction.Up | Direction.Right | Direction.Down;
                    case TileType.Cross: return Direction.All;
                    case TileType.Battery: return Direction.Right;
                    case TileType.Lamp: return Direction.Left;
                    case TileType.ShortCircuit: return Direction.All;
                    default: return Direction.None;
                }
            }
        }

        // Dönüş uygulanmış gerçek bağlantılar
        public Direction Connections
        {
            get
            {
                Direction d = BaseConnections;
                for (int i = 0; i < Rotation; i++)
                    d = DirectionHelper.RotateClockwise(d);
                return d;
            }
        }

        public bool HasConnection(Direction d) => (Connections & d) != 0;

        // Oyuncu tıklayınca çağrılır; döndüyse true
        public bool Rotate()
        {
            if (IsFixed) return false;
            Rotation = (Rotation + 1) % 4;
            return true;
        }
    }
}