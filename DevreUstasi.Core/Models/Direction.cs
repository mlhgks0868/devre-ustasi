using System;

namespace DevreUstasi.Core.Models
{
    // Parçanın açık olduğu yönler. [Flags] sayesinde birden fazla yön
    // tek değerde tutulur: Up | Down = 5
    [Flags]
    public enum Direction
    {
        None = 0,
        Up = 1,
        Right = 2,
        Down = 4,
        Left = 8,
        All = Up | Right | Down | Left
    }

    public static class DirectionHelper
    {
        public static readonly Direction[] Each =
            { Direction.Up, Direction.Right, Direction.Down, Direction.Left };

        // Saat yönünde 90°: Up→Right→Down→Left→Up (bitleri sola kaydırır)
        public static Direction RotateClockwise(Direction d)
        {
            int v = (int)d;
            return (Direction)(((v << 1) | (v >> 3)) & 0xF);
        }

        public static Direction Opposite(Direction d)
        {
            switch (d)
            {
                case Direction.Up: return Direction.Down;
                case Direction.Down: return Direction.Up;
                case Direction.Left: return Direction.Right;
                case Direction.Right: return Direction.Left;
                default: return Direction.None;
            }
        }

        // Bir yöne bir adım gidince x ve y'nin değişimi
        public static void Offset(Direction d, out int dx, out int dy)
        {
            dx = 0; dy = 0;
            switch (d)
            {
                case Direction.Up: dy = -1; break;
                case Direction.Down: dy = 1; break;
                case Direction.Left: dx = -1; break;
                case Direction.Right: dx = 1; break;
            }
        }
    }
}