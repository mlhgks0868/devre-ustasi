using System;
using System.Collections.Generic;
using System.Globalization;
using DevreUstasi.Core.Interfaces;
using DevreUstasi.Core.Models;

namespace DevreUstasi.Data.Repositories
{
    public class SqliteScoreRepository : IScoreRepository
    {
        private readonly Database _db;

        public SqliteScoreRepository(Database db) { _db = db; }

        public void Save(int userId, GameResult r)
        {
            using (var c = _db.Open())
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Scores
                    (UserId, LevelId, LevelName, Completed, Score, Moves, TimeSeconds, ShortCircuits, PlayedAt)
                    VALUES (@uid, @lid, @lname, @done, @score, @moves, @time, @sc, @at)";
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@lid", r.LevelId);
                cmd.Parameters.AddWithValue("@lname", r.LevelName);
                cmd.Parameters.AddWithValue("@done", r.Completed ? 1 : 0);
                cmd.Parameters.AddWithValue("@score", r.Score);
                cmd.Parameters.AddWithValue("@moves", r.Moves);
                cmd.Parameters.AddWithValue("@time", r.TimeSeconds);
                cmd.Parameters.AddWithValue("@sc", r.ShortCircuits);
                cmd.Parameters.AddWithValue("@at", r.PlayedAt.ToString("o", CultureInfo.InvariantCulture));
                cmd.ExecuteNonQuery();
            }
        }

        public IList<GameResult> GetByUser(int userId)
        {
            var list = new List<GameResult>();
            using (var c = _db.Open())
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Scores WHERE UserId = @uid ORDER BY Id";
                cmd.Parameters.AddWithValue("@uid", userId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new GameResult
                        {
                            LevelId = Convert.ToInt32(r["LevelId"]),
                            LevelName = r["LevelName"].ToString(),
                            Completed = Convert.ToInt32(r["Completed"]) == 1,
                            Score = Convert.ToInt32(r["Score"]),
                            Moves = Convert.ToInt32(r["Moves"]),
                            TimeSeconds = Convert.ToInt32(r["TimeSeconds"]),
                            ShortCircuits = Convert.ToInt32(r["ShortCircuits"]),
                            PlayedAt = DateTime.Parse(r["PlayedAt"].ToString(), CultureInfo.InvariantCulture,
                                                      DateTimeStyles.RoundtripKind)
                        });
            }
            return list;
        }
    }
}