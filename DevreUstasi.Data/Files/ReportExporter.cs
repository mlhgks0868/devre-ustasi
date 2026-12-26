using System.Collections.Generic;
using System.IO;
using System.Text;
using DevreUstasi.Core.Models;

namespace DevreUstasi.Data.Files
{
    public static class ReportExporter
    {
        public static void SaveResultReport(string path, string username, GameResult r)
        {
            var sb = new StringBuilder();
            sb.AppendLine("======================================");
            sb.AppendLine("      DEVRE USTASI - OYUN RAPORU");
            sb.AppendLine("======================================");
            sb.AppendLine("Oyuncu     : " + username);
            sb.AppendLine("Tarih      : " + r.PlayedAt.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine("Seviye     : " + r.LevelName);
            sb.AppendLine("Durum      : " + (r.Completed ? "Tamamlandı" : "Süre doldu"));
            sb.AppendLine("Puan       : " + r.Score);
            sb.AppendLine("Hamle      : " + r.Moves);
            sb.AppendLine("Süre       : " + r.TimeSeconds + " sn");
            sb.AppendLine("Kısa devre : " + r.ShortCircuits);
            sb.AppendLine("======================================");
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        // Noktalı virgül + BOM'lu UTF-8: Türkçe Excel doğru açar
        public static void SaveScoresCsv(string path, string username, IEnumerable<GameResult> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Oyuncu;Tarih;Seviye;Durum;Puan;Hamle;Süre (sn);Kısa Devre");
            foreach (var r in rows)
                sb.AppendLine(string.Join(";", username, r.PlayedAt.ToString("dd.MM.yyyy HH:mm"),
                    r.LevelName, r.Completed ? "Tamamlandı" : "Süre doldu",
                    r.Score, r.Moves, r.TimeSeconds, r.ShortCircuits));
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
    }
}