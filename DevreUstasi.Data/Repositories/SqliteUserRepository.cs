using System;
using System.Globalization;
using System.Security.Cryptography;
using DevreUstasi.Core.Interfaces;
using DevreUstasi.Core.Models;

namespace DevreUstasi.Data.Repositories
{
    public class SqliteUserRepository : IUserRepository
    {
        private const int Iterations = 10000;
        private readonly Database _db;

        public SqliteUserRepository(Database db) { _db = db; }

        public User Register(string username, string password)
        {
            username = (username ?? "").Trim();
            password = password ?? "";
            if (username.Length < 3) throw new ArgumentException("Kullanıcı adı en az 3 karakter olmalı.");
            if (password.Length < 4) throw new ArgumentException("Şifre en az 4 karakter olmalı.");
            if (Exists(username)) throw new ArgumentException("Bu kullanıcı adı zaten alınmış.");

            // Her kullanıcıya rastgele tuz: aynı şifreler bile farklı hash üretir
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            DateTime now = DateTime.Now;

            using (var c = _db.Open())
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Users (Username, PasswordHash, Salt, CreatedAt) VALUES (@u, @h, @s, @t)";
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@h", Hash(password, salt));
                cmd.Parameters.AddWithValue("@s", Convert.ToBase64String(salt));
                cmd.Parameters.AddWithValue("@t", now.ToString("o", CultureInfo.InvariantCulture));
                cmd.ExecuteNonQuery();
                return new User { Id = (int)c.LastInsertRowId, Username = username, CreatedAt = now };
            }
        }

        public User Login(string username, string password)
        {
            using (var c = _db.Open())
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Username, PasswordHash, Salt, CreatedAt FROM Users WHERE Username = @u";
                cmd.Parameters.AddWithValue("@u", (username ?? "").Trim());
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    byte[] salt = Convert.FromBase64String(r["Salt"].ToString());
                    if (!SlowEquals(r["PasswordHash"].ToString(), Hash(password ?? "", salt))) return null;
                    return new User
                    {
                        Id = Convert.ToInt32(r["Id"]),
                        Username = r["Username"].ToString(),
                        CreatedAt = DateTime.Parse(r["CreatedAt"].ToString(), CultureInfo.InvariantCulture,
                                                   DateTimeStyles.RoundtripKind)
                    };
                }
            }
        }

        public bool Exists(string username)
        {
            using (var c = _db.Open())
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = @u";
                cmd.Parameters.AddWithValue("@u", (username ?? "").Trim());
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        private static string Hash(string password, byte[] salt)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(kdf.GetBytes(32));
        }

        // Sabit süreli karşılaştırma (zamanlama saldırılarına karşı)
        private static bool SlowEquals(string a, string b)
        {
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}