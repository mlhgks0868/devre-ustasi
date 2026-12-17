using System.Collections.Generic;
using DevreUstasi.Core.Models;

namespace DevreUstasi.Core.Logic
{
    public class CircuitResult
    {
        public bool AllLampsLit { get; internal set; }
        public bool IsShortCircuit { get; internal set; }
        // Akımın her hücreye kaç adımda ulaştığı; -1 = ulaşmadı
        public int[,] Distance { get; internal set; }
        public int MaxDistance { get; internal set; }
        public bool IsSolved => AllLampsLit && !IsShortCircuit;
    }

    public static class CircuitSolver
    {
        public static CircuitResult Solve(Board board)
        {
            int w = board.Width, h = board.Height;
            var dist = new int[w, h];
            var queue = new Queue<int>(); // hücre indeksi: y * w + x
            int lampCount = 0, litLamps = 0, max = 0;
            bool shortCircuit = false;

            // 1) Sıfırla, lambaları say, pilleri kuyruğa ekle
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                {
                    Tile t = board[x, y];
                    t.IsPowered = false;
                    dist[x, y] = -1;
                    if (t.Type == TileType.Lamp) lampCount++;
                    if (t.Type == TileType.Battery)
                    {
                        dist[x, y] = 0;
                        queue.Enqueue(y * w + x);
                    }
                }

            // 2) BFS: akımı yay
            while (queue.Count > 0)
            {
                int idx = queue.Dequeue();
                int cx = idx % w, cy = idx / w;
                Tile cur = board[cx, cy];
                cur.IsPowered = true;

                if (cur.Type == TileType.Lamp) litLamps++;
                if (cur.Type == TileType.ShortCircuit) shortCircuit = true;
                if (dist[cx, cy] > max) max = dist[cx, cy];

                foreach (Direction dir in DirectionHelper.Each)
                {
                    if (!cur.HasConnection(dir)) continue;

                    DirectionHelper.Offset(dir, out int dx, out int dy);
                    int nx = cx + dx, ny = cy + dy;
                    if (!board.InBounds(nx, ny) || dist[nx, ny] != -1) continue;

                    // Komşu da bize bakıyor olmalı
                    if (!board[nx, ny].HasConnection(DirectionHelper.Opposite(dir))) continue;

                    dist[nx, ny] = dist[cx, cy] + 1;
                    queue.Enqueue(ny * w + nx);
                }
            }

            return new CircuitResult
            {
                AllLampsLit = lampCount > 0 && litLamps == lampCount,
                IsShortCircuit = shortCircuit,
                Distance = dist,
                MaxDistance = max
            };
        }
    }
}