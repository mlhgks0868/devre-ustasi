using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DevreUstasi.Core.Models;
using DevreUstasi.Data.Files;
using DevreUstasi.WinForms.Controls;

namespace DevreUstasi.WinForms.Forms
{
    public partial class FrmSonuc : Form
    {
        private readonly string _username;
        private readonly GameResult _result;
        private readonly IList<GameResult> _history;

        // Dönüş: OK = menüye dön, Retry = tekrar oyna
        public FrmSonuc(string username, GameResult result, IList<GameResult> history)
        {
            InitializeComponent();
            _username = username;
            _result = result;
            _history = history;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Devre Ustası - Sonuç";
            ClientSize = new Size(660, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;

            bool record = _result.Completed && _history
                .Where(h => h.Completed && h.LevelId == _result.LevelId)
                .All(h => h.Score <= _result.Score);

            var title = Theme.MakeLabel(_result.Completed ? "DEVRE TAMAMLANDI!" : "SÜRE DOLDU",
                _result.Completed ? Theme.Success : Theme.Danger, ContentAlignment.BottomCenter, 24f);
            title.Dock = DockStyle.Top;
            title.Height = 64;

            var sub = Theme.MakeLabel(_result.LevelName + (record ? "    ★ YENİ REKOR!" : ""),
                record ? Theme.Warning : Theme.TextDim, ContentAlignment.MiddleCenter, 11f);
            sub.Dock = DockStyle.Top;
            sub.Height = 34;

            // --- İstatistik kartları ---
            var stats = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 100,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(16, 6, 16, 6),
                BackColor = Theme.Background
            };
            for (int i = 0; i < 4; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            stats.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            stats.Controls.Add(MakeStat(_result.Score.ToString(), "PUAN", Theme.Accent), 0, 0);
            stats.Controls.Add(MakeStat(_result.Moves.ToString(), "HAMLE", Theme.TextColor), 1, 0);
            stats.Controls.Add(MakeStat(_result.TimeSeconds + " sn", "SÜRE", Theme.Warning), 2, 0);
            stats.Controls.Add(MakeStat(_result.ShortCircuits.ToString(), "KISA DEVRE",
                _result.ShortCircuits > 0 ? Theme.Danger : Theme.TextColor), 3, 0);

            // --- Düğmeler ---
            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12),
                BackColor = Theme.Surface
            };
            var btnMenu = Theme.MakeButton("MENÜYE DÖN", Theme.TextDim);
            btnMenu.Width = 150;
            btnMenu.DialogResult = DialogResult.OK;
            var btnRetry = Theme.MakeButton("TEKRAR OYNA", Theme.Accent);
            btnRetry.Width = 150;
            btnRetry.DialogResult = DialogResult.Retry;
            var btnSave = Theme.MakeButton("RAPORU KAYDET", Theme.Success);
            btnSave.Width = 170;
            btnSave.Click += (s, e) => SaveReport();
            buttons.Controls.AddRange(new Control[] { btnMenu, btnRetry, btnSave });

            var chartHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 8) };
            chartHost.Controls.Add(BuildChart());

            // Dock sırası: Fill önce, en üstteki en son
            Controls.Add(chartHost);
            Controls.Add(buttons);
            Controls.Add(stats);
            Controls.Add(sub);
            Controls.Add(title);
            AcceptButton = btnMenu;
        }

        private static Control MakeStat(string value, string caption, Color color)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Margin = new Padding(6) };
            var v = Theme.MakeLabel(value, color, ContentAlignment.BottomCenter, 20f);
            v.Dock = DockStyle.Top;
            v.Height = 48;
            var c = Theme.MakeLabel(caption, Theme.TextDim, ContentAlignment.TopCenter, 9f, false);
            p.Controls.Add(c);
            p.Controls.Add(v);
            return p;
        }

        // Her seviyedeki en iyi denemenin hamle ve süresi
        private Chart BuildChart()
        {
            var chart = new Chart { Dock = DockStyle.Fill };
            chart.ChartAreas.Add(new ChartArea("main"));
            chart.Legends.Add(new Legend("legend"));
            chart.Titles.Add("Seviyelere göre en iyi denemen: hamle ve süre");

            var moves = new Series("Hamle")
            { ChartType = SeriesChartType.Column, Color = Theme.Accent, IsValueShownAsLabel = true };
            var time = new Series("Süre (sn)")
            { ChartType = SeriesChartType.Column, Color = Theme.Warning, IsValueShownAsLabel = true };

            var bestPerLevel = _history.Where(h => h.Completed)
                .GroupBy(h => h.LevelId).OrderBy(g => g.Key)
                .Select(g => g.OrderByDescending(h => h.Score).First());
            foreach (var b in bestPerLevel)
            {
                moves.Points.AddXY(b.LevelName, b.Moves);
                time.Points.AddXY(b.LevelName, b.TimeSeconds);
            }
            if (!_result.Completed) // Başarısız deneme de grafikte görünsün
            {
                moves.Points.AddXY(_result.LevelName + " (son)", _result.Moves);
                time.Points.AddXY(_result.LevelName + " (son)", _result.TimeSeconds);
            }

            chart.Series.Add(moves);
            chart.Series.Add(time);
            ChartStyler.Apply(chart);
            return chart;
        }

        private void SaveReport()
        {
            using (var dlg = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = "DevreUstasi_Rapor_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt"
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    ReportExporter.SaveResultReport(dlg.FileName, _username, _result);
                    MessageBox.Show(this, "Rapor kaydedildi:\n" + dlg.FileName, "Rapor",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}