using System;
using System.IO;
using System.Windows.Forms;
using DevreUstasi.Core.Models;
using DevreUstasi.Data.Files;
using DevreUstasi.Data.Repositories;
using DevreUstasi.WinForms.Forms;

namespace DevreUstasi.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string baseDir = Application.StartupPath;
            var db = new Database(Path.Combine(baseDir, "devreustasi.db"));
            db.EnsureCreated();

            var users = new SqliteUserRepository(db);
            var scores = new SqliteScoreRepository(db);
            var levels = new JsonLevelRepository(Path.Combine(baseDir, "Levels"));

            // Giriş → Menü → (Çıkış Yap ile tekrar Giriş)
            while (true)
            {
                User user;
                using (var login = new FrmGiris(users))
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                    user = login.LoggedInUser;
                }
                using (var menu = new FrmAnaMenu(user, levels, scores))
                {
                    menu.ShowDialog();
                    if (!menu.LogoutRequested) return;
                }
            }
        }
    }
}