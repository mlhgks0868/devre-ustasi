using System;

namespace DevreUstasi.Core.Logic
{
    public static class ScoreCalculator
    {
        public const int BasePoints = 1000;
        public const int MovePenalty = 10;  // her hamle -10
        public const int TimeBonus = 5;     // kalan her saniye +5
        public const int MinScore = 100;    // bitiren en az 100 alır

        public static int Calculate(int moves, int remainingSeconds)
        {
            int score = BasePoints
                      - moves * MovePenalty
                      + Math.Max(0, remainingSeconds) * TimeBonus;
            return Math.Max(score, MinScore);
        }
    }
}