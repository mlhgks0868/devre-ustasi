using System.Collections.Generic;

namespace DevreUstasi.Core.Models
{
    // JSON dosyasından okunan seviye tanımı
    public class LevelDefinition
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int TimeLimitSeconds { get; set; } // 0 = süre yok
        public bool HasTutorial { get; set; }
        public List<TilePlacement> Tiles { get; set; } = new List<TilePlacement>();
    }

    public class TilePlacement
    {
        public int X { get; set; }
        public int Y { get; set; }
        public TileType Type { get; set; }
        public int Rotation { get; set; } // Başlangıç (karışık) dönüşü
        public bool IsFixed { get; set; }
    }
}