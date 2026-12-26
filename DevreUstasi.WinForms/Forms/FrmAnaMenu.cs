using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevreUstasi.Core.Interfaces;
using DevreUstasi.Core.Models;
using DevreUstasi.WinForms.Controls;

namespace DevreUstasi.WinForms.Forms
{
    public partial class FrmAnaMenu : Form
    {
        private readonly User _user;
        private readonly ILevelRepository _levels;
        private readonly IScoreRepository _scores;
        private readonly IList<LevelDefinition> _levelList;
        private readonly Dictionary<int, ToolStripMenuItem> _levelMenuItems = new Dictionary<int, ToolStripMenuItem>();
        private FlowLayoutPanel _levelPanel;

        public bool LogoutRequested { get; private set; }

        public FrmAnaMenu(User user, ILevelRepository levels, IScoreRepository scores)
        {
            InitializeComponent();
            _user = user;
            _levels = levels;
            _scores = scores;
            _levelList = _levels.LoadAll();
            BuildUi();
            RefreshLevels();
        }

        private void BuildUi()
        {
            Text = "Devre Ustası";
            ClientSize = new Size(580, 560);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;

            // --- Menü ---
            var menu = new MenuStrip();
            var mnuGame = new ToolStripMenuItem("Oyun");
            foreach (var level in _levelList)
            {
                var item = new ToolStripMenuItem(level.Name, null, (s, e) => StartGame(level));
                _levelMenuItems[level.Id] = item;
                mnuGame.DropDownItems.Add(item);
            }
            mnuGame.DropDownItems.Add(new ToolStripSeparator());
            mnuGame.DropDownItems.Add("Kapat", null, (s, e) => Close());

            var mnuAccount = new ToolStripMenuItem("Hesap");
            mnuAccount.DropDownItems.Add("Çıkış Yap (" + _user.Username + ")", null, (s, e) =>
            {
                LogoutRequested = true;
                Close();
            });

            var mnuFile = new ToolStripMenuItem("Dosya");
            mnuFile.DropDownItems.Add("Skorları CSV'ye Aktar...", null, (s, e) =>
                FrmSkorlar.ExportCsvWithDialog(this, _user.Username, _scores.GetByUser(_user.Id)));

            var mnuScores = new ToolStripMenuItem("Skorlar");
            mnuScores.DropDownItems.Add("Skor Geçmişi ve Grafik", null, (s, e) => OpenScores());

            var mnuHelp = new ToolStripMenuItem("Yardım");
            mnuHelp.DropDownItems.Add("Hakkında", null, (s, e) => MessageBox.Show(
                "Devre Ustası v0.1\nElektrik Devresi Bulmaca Oyunu\n\nGörsel Programlama Dersi Projesi",
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information));

            menu.Items.AddRange(new ToolStripItem[] { mnuFile, mnuGame, mnuScores, mnuAccount, mnuHelp });
            Theme.ApplyMenu(menu);
            MainMenuStrip = menu;

            // --- Başlık ---
            var header = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = Theme.Background };
            var title = new Label
            {
                Text = "DEVRE USTASI",
                Dock = DockStyle.Top,
                Height = 70,
                ForeColor = Theme.Accent,
                Font = Theme.MakeFont(30f, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomCenter
            };
            var welcome = new Label
            {
                Text = "Hoş geldin, " + _user.Username + "!  Bir seviye seç.",
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Theme.TextDim,
                Font = Theme.MakeFont(11f),
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(welcome);
            header.Controls.Add(title);

            // --- Seviye düğmeleri ---
            _levelPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(60, 10, 60, 10),
                BackColor = Theme.Background,
                AutoScroll = true
            };

            Controls.Add(_levelPanel);
            Controls.Add(header);
            Controls.Add(menu);
        }

        // Seviye kilitleri ve en iyi skorlar
        private void RefreshLevels()
        {
            _levelPanel.Controls.Clear();
            var history = _scores.GetByUser(_user.Id);

            for (int i = 0; i < _levelList.Count; i++)
            {
                var level = _levelList[i];
                bool unlocked = i == 0 ||
                    history.Any(r => r.Completed && r.LevelId == _levelList[i - 1].Id);
                int best = history.Where(r => r.Completed && r.LevelId == level.Id)
                                  .Select(r => r.Score).DefaultIfEmpty(0).Max();

                string info = !unlocked ? "   (Kilitli: önceki seviyeyi bitir)"
                            : best > 0 ? "   ★ En iyi: " + best
                            : "";
                var btn = Theme.MakeButton(level.Name + info, unlocked ? Theme.Accent : Theme.TextDim);
                btn.Width = 440;
                btn.Height = 64;
                btn.Enabled = unlocked;
                btn.Margin = new Padding(0, 0, 0, 14);
                btn.Click += (s, e) => StartGame(level);
                _levelPanel.Controls.Add(btn);

                _levelMenuItems[level.Id].Enabled = unlocked;
            }
            var btnScores = Theme.MakeButton("SKOR GEÇMİŞİ VE GRAFİK", Theme.Warning);
            btnScores.Width = 440;
            btnScores.Height = 50;
            btnScores.Margin = new Padding(0, 10, 0, 0);
            btnScores.Click += (s, e) => OpenScores();
            _levelPanel.Controls.Add(btnScores);
        }

        private void StartGame(LevelDefinition level)
        {
            Hide();
            bool playAgain = true;
            while (playAgain)
            {
                GameResult result;
                using (var game = new FrmOyun(level))
                {
                    game.ShowDialog();
                    result = game.Result; // Oyun formundan gelen veri
                }
                if (result == null) break; // Yarıda bırakıldı

                _scores.Save(_user.Id, result);

                // Sonuç formuna veri aktarımı; Retry dönerse aynı seviye tekrar açılır
                using (var frm = new FrmSonuc(_user.Username, result, _scores.GetByUser(_user.Id)))
                    playAgain = frm.ShowDialog() == DialogResult.Retry;
            }
            Show();
            DialogResult = DialogResult.None; // Gizle/göster sonrası menü formu açık kalsın
            RefreshLevels();
        }

        private void OpenScores()
        {
            using (var frm = new FrmSkorlar(_user.Username, _scores.GetByUser(_user.Id)))
                frm.ShowDialog(this);
        }
    }
}