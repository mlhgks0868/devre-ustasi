using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace DevreUstasi.WinForms.Controls
{
    public static class ChartStyler
    {
        public static void Apply(Chart chart)
        {
            chart.BackColor = Theme.Background;
            foreach (Title t in chart.Titles)
            {
                t.ForeColor = Theme.TextColor;
                t.Font = Theme.MakeFont(11f, FontStyle.Bold);
            }
            foreach (Legend l in chart.Legends)
            {
                l.BackColor = Theme.Background;
                l.ForeColor = Theme.TextColor;
                l.Docking = Docking.Bottom;
                l.Alignment = StringAlignment.Center;
            }
            foreach (ChartArea a in chart.ChartAreas)
            {
                a.BackColor = Theme.Surface;
                foreach (Axis axis in new[] { a.AxisX, a.AxisY })
                {
                    axis.LabelStyle.ForeColor = Theme.TextDim;
                    axis.LineColor = Theme.Border;
                    axis.MajorGrid.LineColor = Theme.Border;
                    axis.MajorTickMark.LineColor = Theme.Border;
                    axis.TitleForeColor = Theme.TextDim;
                }
                a.AxisX.MajorGrid.Enabled = false;
                a.AxisX.Interval = 1;
            }
            foreach (Series s in chart.Series)
            {
                s.LabelForeColor = Theme.TextColor;
                s.Font = Theme.MakeFont(9f);
            }
        }
    }
}