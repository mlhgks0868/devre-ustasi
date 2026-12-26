using System;

namespace DevreUstasi.Core.Models
{
    // Oyun formundan sonuç formuna taşınan veri (formlar arası veri alışverişi)
    public class GameResult
    {
        public int LevelId { get; set; }
        public string LevelName { get; set; }
        public bool Completed { get; set; }
        public int Score { get; set; }
        public int Moves { get; set; }
        public int TimeSeconds { get; set; }
        public int ShortCircuits { get; set; }
        public DateTime PlayedAt { get; set; } = DateTime.Now;
    }
}