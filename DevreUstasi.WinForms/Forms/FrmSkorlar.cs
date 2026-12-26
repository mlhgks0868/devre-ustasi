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
    public partial class FrmSkorlar : Form
    {
        private readonly string _username;
        private readonly IList<GameResult> _history;

        public FrmSkorlar(string username, IList<GameResult> history)
        {
            InitializeComponent();
            _username = username;
            _history = history;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Devre Ustası - Skor Geçmişi (" + _username + ")";
            ClientSize = new Size(780, 700);
            MinimumSize = new Size(600, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Background;

            // --- Özet ---
            int total = _history.Count;
            int done = _history.Count(h => h.Completed);
            int best = _history.Select(h => h.Score).DefaultIfEmpty(0).Max();
            var summary = Theme.MakeLabel(
                "Toplam oyun: " + total + "     Tamamlanan: " + done + "     En yüksek puan: " + best,
                Theme.Accent, ContentAlignment.MiddleCenter, 11f);
            summary.Dock = DockStyle.Top;
            summary.Height = 48;
            summary.BackColor = Theme.Surface;

            // --- Tablo ---
            var grid = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 250,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Theme.Background,
                GridColor = Theme.Border,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Surface;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Accent;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Surface;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(10f, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Theme.Background;
            grid.DefaultCellStyle.ForeColor = Theme.TextColor;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Blend(Theme.Background, Theme.Accent, 0.25f);
            grid.DefaultCellStyle.SelectionForeColor = Theme.TextColor;
            grid.DefaultCellStyle.Font = Theme.MakeFont(10f);
            grid.RowTemplate.Height = 30;

            foreach (var col in new[] { "Tarih", "Seviye", "Durum", "Puan", "Hamle", "Süre", "Kısa Devre" })
                grid.Columns.Add(col, col);

            foreach (var r in _history.AsEnumerable().Reverse()) // En yeni en üstte
            {
                int idx = grid.Rows.Add(r.PlayedAt.ToString("dd.MM.yyyy HH:mm"), r.LevelName,
                    r.Completed ? "Tamamlandı" : "Süre doldu", r.Score, r.Moves, r.TimeSeconds + " sn",
                    r.ShortCircuits);
                if (!r.Completed) grid.Rows[idx].DefaultCellStyle.ForeColor = Theme.Danger;
            }

            // --- Düğmeler ---
            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12),
                BackColor = Theme.Surface
            };
            var btnClose = Theme.MakeButton("KAPAT", Theme.TextDim);
            btnClose.Width = 130;
            btnClose.DialogResult = DialogResult.OK;
            var btnCsv = Theme.MakeButton("CSV'YE AKTAR", Theme.Success);
            btnCsv.Width = 170;
            btnCsv.Click += (s, e) => ExportCsvWithDialog(this, _username, _history);
            buttons.Controls.AddRange(new Control[] { btnClose, btnCsv });

            var chartHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 8) };
            chartHost.Controls.Add(BuildChart());

            Controls.Add(chartHost);
            Controls.Add(buttons);
            Controls.Add(grid);
            Controls.Add(summary);
            CancelButton = btnClose;
        }

        // Her seviye için deneme sırasına göre puan çizgisi
        private Chart BuildChart()
        {
            var chart = new Chart { Dock = DockStyle.Fill };
            var area = new ChartArea("main");
            area.AxisX.Title = "Deneme";
            area.AxisY.Title = "Puan";
            chart.ChartAreas.Add(area);
            chart.Legends.Add(new Legend("legend"));
            chart.Titles.Add(_history.Count == 0 ? "Henüz oyun yok" : "Puan gelişimi");

            Color[] colors = { Theme.Accent, Theme.Warning, Theme.Success, Theme.Danger };
            int ci = 0;
            foreach (var g in _history.GroupBy(h => h.LevelName))
            {
                var s = new Series(g.Key)
                {
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 3,
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 9,
                    Color = colors[ci++ % colors.Length]
                };
                int i = 1;
                foreach (var r in g) s.Points.AddXY(i++, r.Score);
                chart.Series.Add(s);
            }
            ChartStyler.Apply(chart);
            return chart;
        }

        // Ana menüden de kullanılır
        public static void ExportCsvWithDialog(IWin32Window owner, string username, IList<GameResult> rows)
        {
            if (rows.Count == 0)
            {
                MessageBox.Show(owner, "Henüz kayıtlı skor yok.", "Dışa Aktar");
                return;
            }
            using (var dlg = new SaveFileDialog
            {
                Filter = "CSV dosyası (*.csv)|*.csv",
                FileName = "DevreUstasi_Skorlar_" + username + ".csv"
            })
            {
                if (dlg.ShowDialog(owner) != DialogResult.OK) return;
                try
                {
                    ReportExporter.SaveScoresCsv(dlg.FileName, username, rows);
                    MessageBox.Show(owner, "Skorlar kaydedildi:\n" + dlg.FileName, "Dışa Aktar",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(owner, "Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}