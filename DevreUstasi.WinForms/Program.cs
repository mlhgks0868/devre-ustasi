using System;
using System.IO;
using System.Windows.Forms;
using DevreUstasi.Data.Files;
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

            // GEÇİCİ TEST: Seviye 2'yi aç. Sonraki aşamada giriş ekranıyla değişecek.
            var levels = new JsonLevelRepository(Path.Combine(Application.StartupPath, "Levels"));
            using (var game = new FrmOyun(levels.Load(2)))
            {
                game.ShowDialog();
                if (game.Result != null)
                    MessageBox.Show("Tamamlandı: " + game.Result.Completed +
                                    "\nPuan: " + game.Result.Score +
                                    "\nHamle: " + game.Result.Moves +
                                    "\nSüre: " + game.Result.TimeSeconds + " sn" +
                                    "\nKısa devre: " + game.Result.ShortCircuits);
            }
        }
    }
}