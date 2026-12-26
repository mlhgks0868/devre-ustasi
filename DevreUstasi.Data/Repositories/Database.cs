using System.Data.SQLite;

namespace DevreUstasi.Data.Repositories
{
    public class Database
    {
        private readonly string _connectionString;

        public Database(string filePath)
        {
            _connectionString = "Data Source=" + filePath + ";Version=3;Foreign Keys=True;";
        }

        public SQLiteConnection Open()
        {
            var c = new SQLiteConnection(_connectionString);
            c.Open(); // Dosya yoksa SQLite otomatik oluşturur
            return c;
        }

        public void EnsureCreated()
        {
            using (var c = Open())
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    Salt         TEXT NOT NULL,
    CreatedAt    TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Scores (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId        INTEGER NOT NULL REFERENCES Users(Id),
    LevelId       INTEGER NOT NULL,
    LevelName     TEXT,
    Completed     INTEGER NOT NULL,
    Score         INTEGER NOT NULL,
    Moves         INTEGER NOT NULL,
    TimeSeconds   INTEGER NOT NULL,
    ShortCircuits INTEGER NOT NULL,
    PlayedAt      TEXT NOT NULL
);";
                cmd.ExecuteNonQuery();
            }
        }
    }
}