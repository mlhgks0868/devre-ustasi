using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DevreUstasi.Core.Logic;
using DevreUstasi.Core.Models;
using DevreUstasi.WinForms.Controls;

namespace DevreUstasi.WinForms.Forms
{
    public partial class FrmOyun : Form
    {
        private readonly LevelDefinition _level;
        private readonly BoardControl _board = new BoardControl();
        private readonly Timer _gameTimer = new Timer { Interval = 200 };
        private readonly Stopwatch _watch = new Stopwatch();
        private Label _lblLevel, _lblMoves, _lblTime, _lblStatus;
        private ToolStripMenuItem _mnuPause;
        private int _shortCircuits, _penaltySeconds;
        private bool _finished;

        // Formlar arası veri: oyun bitince sonuç buradan okunur
        public GameResult Result { get; private set; }

        public FrmOyun(LevelDefinition level)
        {
            InitializeComponent();
            _level = level;
            BuildUi();
            StartLevel();
        }

        private bool HasTimeLimit => _level.TimeLimitSeconds > 0;
        private int ElapsedSeconds => (int)_watch.Elapsed.TotalSeconds + _penaltySeconds;
        private int RemainingSeconds => Math.Max(0, _level.TimeLimitSeconds - ElapsedSeconds);

        private void BuildUi()
        {
            Text = "Devre Ustası - " + _level.Name;
            ClientSize = new Size(640, 720);
            MinimumSize = new Size(480, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;

            // --- Menü ---
            var menu = new MenuStrip();
            var mnuGame = new ToolStripMenuItem("Oyun");
            var mnuRestart = new ToolStripMenuItem("Yeniden Başlat", null, (s, e) => StartLevel())
            { ShortcutKeys = Keys.Control | Keys.R };
            _mnuPause = new ToolStripMenuItem("Duraklat", null, (s, e) => TogglePause())
            { ShortcutKeys = Keys.Control | Keys.P };
            var mnuExit = new ToolStripMenuItem("Menüye Dön", null, (s, e) => Close());
            mnuGame.DropDownItems.AddRange(new ToolStripItem[]
                { mnuRestart, _mnuPause, new ToolStripSeparator(), mnuExit });
            var mnuHelp = new ToolStripMenuItem("Yardım");
            mnuHelp.DropDownItems.Add("Nasıl Oynanır?", null, (s, e) => ShowHelp());
            menu.Items.AddRange(new ToolStripItem[] { mnuGame, mnuHelp });
            Theme.ApplyMenu(menu);
            MainMenuStrip = menu;

            // --- Üst bilgi paneli ---
            var top = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Theme.Surface,
                Padding = new Padding(12, 0, 12, 0)
            };
            for (int i = 0; i < 3; i++) top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            top.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _lblLevel = Theme.MakeLabel(_level.Name, Theme.Accent, ContentAlignment.MiddleLeft, 11f);
            _lblMoves = Theme.MakeLabel("", Theme.TextColor, ContentAlignment.MiddleCenter);
            _lblTime = Theme.MakeLabel("", Theme.TextColor, ContentAlignment.MiddleRight);
            top.Controls.Add(_lblLevel, 0, 0);
            top.Controls.Add(_lblMoves, 1, 0);
            top.Controls.Add(_lblTime, 2, 0);

            // --- Alt durum çubuğu ---
            _lblStatus = Theme.MakeLabel("", Theme.TextDim, ContentAlignment.MiddleCenter, 11f);
            _lblStatus.Dock = DockStyle.Bottom;
            _lblStatus.Height = 40;
            _lblStatus.BackColor = Theme.Surface;

            // --- Tahta ---
            var boardHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Theme.Background };
            _board.Dock = DockStyle.Fill;
            boardHost.Controls.Add(_board);

            // Dock sırası: son eklenen önce yerleşir, o yüzden Fill en başta
            Controls.Add(boardHost);
            Controls.Add(_lblStatus);
            Controls.Add(top);
            Controls.Add(menu);

            // --- Olaylar ---
            _board.TileRotated += (s, e) => UpdateLabels();
            _board.ShortCircuit += OnShortCircuit;
            _board.Solved += OnSolved;
            _gameTimer.Tick += (s, e) =>
            {
                UpdateLabels();
                if (HasTimeLimit && RemainingSeconds <= 0) OnTimeUp();
            };
            FormClosed += (s, e) => _gameTimer.Dispose();
        }

        private void StartLevel()
        {
            _board.LoadBoard(Board.FromLevel(_level)); // Dosyadaki karışık hale geri dön
            _shortCircuits = 0;
            _penaltySeconds = 0;
            _finished = false;
            Result = null;
            _watch.Restart();
            _gameTimer.Start();
            _mnuPause.Text = "Duraklat";
            SetStatus("Parçalara tıklayarak döndür. Akımı pilden lambaya ulaştır!", Theme.TextDim);
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            _lblMoves.Text = "Hamle: " + _board.Moves;
            _lblTime.Text = "Süre: " + (HasTimeLimit ? RemainingSeconds : ElapsedSeconds) + " sn";
            _lblTime.ForeColor = HasTimeLimit && RemainingSeconds <= 10 ? Theme.Danger : Theme.TextColor;
        }

        private void SetStatus(string text, Color color)
        {
            _lblStatus.Text = text;
            _lblStatus.ForeColor = color;
        }

        private void TogglePause()
        {
            if (_finished) return;
            if (_watch.IsRunning)
            {
                _watch.Stop();
                _board.IsLocked = true;
                _mnuPause.Text = "Devam Et";
                SetStatus("DURAKLATILDI  (Ctrl+P ile devam et)", Theme.Warning);
            }
            else
            {
                _watch.Start();
                _board.IsLocked = false;
                _mnuPause.Text = "Duraklat";
                SetStatus("", Theme.TextDim);
            }
        }

        private void OnShortCircuit(object sender, EventArgs e)
        {
            _shortCircuits++;
            if (HasTimeLimit)
            {
                _penaltySeconds += 10;
                SetStatus("KISA DEVRE! -10 saniye ceza", Theme.Danger);
            }
            else
                SetStatus("KISA DEVRE! Kırmızı parçaya akım ulaşmamalı.", Theme.Danger);
            UpdateLabels();
        }

        private void OnSolved(object sender, EventArgs e)
        {
            if (_finished) return;
            _finished = true;
            _watch.Stop();
            _gameTimer.Stop();

            int remaining = HasTimeLimit ? RemainingSeconds : 0;
            Result = MakeResult(true, ScoreCalculator.Calculate(_board.Moves, remaining));
            SetStatus("DEVRE TAMAMLANDI!   Puan: " + Result.Score, Theme.Success);

            // Lambanın parladığı görülsün: 1,5 sn sonra formu kapat
            var delay = new Timer { Interval = 1500 };
            delay.Tick += (s, a) =>
            {
                delay.Stop();
                delay.Dispose();
                DialogResult = DialogResult.OK;
                Close();
            };
            delay.Start();
        }

        private void OnTimeUp()
        {
            if (_finished) return;
            _finished = true;
            _watch.Stop();
            _gameTimer.Stop();
            _board.IsLocked = true;
            Result = MakeResult(false, 0);
            SetStatus("SÜRE DOLDU!", Theme.Danger);
            MessageBox.Show("Süre doldu! Devre tamamlanamadı.", "Devre Ustası",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private GameResult MakeResult(bool completed, int score) => new GameResult
        {
            LevelId = _level.Id,
            LevelName = _level.Name,
            Completed = completed,
            Score = score,
            Moves = _board.Moves,
            TimeSeconds = ElapsedSeconds,
            ShortCircuits = _shortCircuits
        };

        private void ShowHelp()
        {
            MessageBox.Show(
                "• Parçalara tıklayarak 90° döndür.\n" +
                "• Pilden (yeşil +) lambaya kesintisiz bir yol kur.\n" +
                "• Kırmızı X kısa devre tuzağıdır, akım ona ulaşmamalı.\n" +
                "• Az hamle ve kalan süre = yüksek puan.\n\n" +
                "Ctrl+R: Yeniden başlat   Ctrl+P: Duraklat",
                "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}