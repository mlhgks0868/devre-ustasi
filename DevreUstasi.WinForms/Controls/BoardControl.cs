using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevreUstasi.Core.Logic;
using DevreUstasi.Core.Models;

namespace DevreUstasi.WinForms.Controls
{
    public class BoardControl : Control
    {
        // --- Neon tema renkleri ---
        static readonly Color BgColor = Color.FromArgb(13, 17, 23);
        static readonly Color CellColor = Color.FromArgb(22, 27, 34);
        static readonly Color FixedCellColor = Color.FromArgb(16, 20, 26);
        static readonly Color CellBorder = Color.FromArgb(48, 54, 61);
        static readonly Color WireOff = Color.FromArgb(70, 78, 92);
        static readonly Color WireOn = Color.FromArgb(0, 229, 255);
        static readonly Color BatteryColor = Color.FromArgb(57, 255, 20);
        static readonly Color LampOn = Color.FromArgb(255, 214, 10);
        static readonly Color DangerColor = Color.FromArgb(255, 59, 59);

        private Board _board;
        private CircuitResult _result;
        private readonly Timer _timer;
        private float _flow;              // Akımın ilerlediği adım (animasyon)
        private float _pulse;             // Lamba parıltısı
        private int _hoverX = -1, _hoverY = -1;
        private int _spinX = -1, _spinY = -1;
        private float _spinAngle;         // Dönme animasyonu: -90 → 0
        private bool _eventRaised;
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private double _lastTime;
        public int Moves { get; private set; }
        public bool IsLocked { get; set; }
        public Board Board => _board;
        public CircuitResult Result => _result;

        public event EventHandler TileRotated;
        public event EventHandler Solved;
        public event EventHandler ShortCircuit;

        public BoardControl()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.StandardDoubleClick, false); // Hızlı tıklamalar kaybolmasın
            BackColor = BgColor;
            _timer = new Timer { Interval = 15 };
            _timer.Tick += OnTick;
        }

        private TutorialStep _tutorial;
        public event EventHandler TutorialAdvance;

        public void ShowTutorialStep(TutorialStep step) // null = öğreticiyi kapat
        {
            _tutorial = step;
            Invalidate();
        }

        public void LoadBoard(Board board)
        {
            _board = board;
            Moves = 0;
            IsLocked = false;
            Recalculate();
            _timer.Start();
        }

        private void Recalculate()
        {
            _result = CircuitSolver.Solve(_board);
            _flow = 0;            // Akım animasyonu pilden yeniden başlasın
            _eventRaised = false;
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (_board == null) return;

            // Delta time: geçen gerçek süre (sn). Hız FPS'ten bağımsız olur.
            double now = _clock.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(now - _lastTime, 0.05);
            _lastTime = now;

            _pulse += 5f * dt;

            if (_spinX >= 0)
            {
                _spinAngle += 500f * dt; // derece/saniye
                if (_spinAngle >= 0) { _spinAngle = 0; _spinX = _spinY = -1; }
            }

            if (_flow <= _result.MaxDistance + 1)
                _flow += 12f * dt; // saniyede 12 hücre
            else if (!_eventRaised)
            {
                _eventRaised = true;
                if (_result.IsShortCircuit)
                    ShortCircuit?.Invoke(this, EventArgs.Empty);
                else if (_result.AllLampsLit)
                {
                    IsLocked = true;
                    Solved?.Invoke(this, EventArgs.Empty);
                }
            }
            Invalidate();
        }

        // ---------- Fare ----------
        private float CellSize => _board == null ? 0 :
            (float)Math.Floor(Math.Min((float)Width / _board.Width, (float)Height / _board.Height));

        private PointF Origin
        {
            get
            {
                float s = CellSize;
                return new PointF((float)Math.Floor((Width - s * _board.Width) / 2f),
                                  (float)Math.Floor((Height - s * _board.Height) / 2f));
            }
        }

        private bool HitTest(Point p, out int cx, out int cy)
        {
            cx = cy = -1;
            if (_board == null || CellSize <= 0) return false;
            PointF o = Origin;
            int x = (int)Math.Floor((p.X - o.X) / CellSize);
            int y = (int)Math.Floor((p.Y - o.Y) / CellSize);
            if (!_board.InBounds(x, y)) return false;
            cx = x; cy = y;
            return true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            HitTest(e.Location, out _hoverX, out _hoverY);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverX = _hoverY = -1;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (IsLocked || _board == null) return;

            // Öğretici: anlatım adımında her tıklama ilerletir
            if (_tutorial != null && !_tutorial.WaitForRotate)
            {
                TutorialAdvance?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (!HitTest(e.Location, out int x, out int y)) return;
            if (_tutorial != null && (x != _tutorial.X || y != _tutorial.Y)) return; // Sadece hedef parça
            if (!_board[x, y].Rotate()) return;

            Moves++;
            _spinX = x; _spinY = y; _spinAngle = -90f;
            Recalculate();
            TileRotated?.Invoke(this, EventArgs.Empty);
            if (_tutorial != null) TutorialAdvance?.Invoke(this, EventArgs.Empty);
        }

        // ---------- Çizim ----------
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(BgColor);
            if (_board == null || CellSize < 4) return;

            float s = CellSize;
            PointF o = Origin;
            for (int x = 0; x < _board.Width; x++)
                for (int y = 0; y < _board.Height; y++)
                    DrawCell(g, x, y, new RectangleF(o.X + x * s, o.Y + y * s, s, s));
            if (_tutorial != null) DrawTutorial(g, s, o);
        }

        private bool IsLit(int x, int y)
        {
            int d = _result.Distance[x, y];
            return d >= 0 && d < _flow;
        }

        private void DrawCell(Graphics g, int x, int y, RectangleF r)
        {
            Tile t = _board[x, y];
            float pad = r.Width * 0.06f;
            RectangleF inner = RectangleF.Inflate(r, -pad, -pad);
            bool hover = x == _hoverX && y == _hoverY && !t.IsFixed && !IsLocked;

            using (GraphicsPath path = RoundedRect(inner, inner.Width * 0.18f))
            using (var fill = new SolidBrush(t.IsFixed ? FixedCellColor : CellColor))
            using (var pen = new Pen(hover ? WireOn : CellBorder, 1.5f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            if (t.Type == TileType.Empty) return;

            bool lit = IsLit(x, y);
            GraphicsState state = g.Save();
            g.TranslateTransform(r.X + r.Width / 2, r.Y + r.Height / 2); // (0,0) = hücre merkezi
            if (x == _spinX && y == _spinY) g.RotateTransform(_spinAngle);
            DrawWires(g, t, r.Width, lit);
            DrawSymbol(g, t, r.Width, lit);
            g.Restore(state);
        }

        private void DrawWires(Graphics g, Tile t, float s, bool lit)
        {
            Color c = t.Type == TileType.ShortCircuit
                ? (lit ? DangerColor : Color.FromArgb(120, DangerColor))
                : (lit ? WireOn : WireOff);
            float half = s / 2f, w = s * 0.14f;

            foreach (Direction d in DirectionHelper.Each)
            {
                if (!t.HasConnection(d)) continue;
                DirectionHelper.Offset(d, out int dx, out int dy);
                var end = new PointF(dx * half, dy * half);

                if (lit) // Neon parıltı: önce kalın-şeffaf, sonra ince-parlak çizgi
                    using (var glow = new Pen(Color.FromArgb(60, c), w * 2.6f) { StartCap = LineCap.Round })
                        g.DrawLine(glow, PointF.Empty, end);
                using (var pen = new Pen(c, w) { StartCap = LineCap.Round })
                    g.DrawLine(pen, PointF.Empty, end);
            }
        }

        private void DrawSymbol(Graphics g, Tile t, float s, bool lit)
        {
            float r = s * 0.22f;
            switch (t.Type)
            {
                case TileType.Battery:
                    var body = new RectangleF(-r, -r * 1.3f, r * 2, r * 2.6f);
                    using (GraphicsPath path = RoundedRect(body, r * 0.4f))
                    using (var fill = new SolidBrush(Color.FromArgb(25, 40, 25)))
                    using (var pen = new Pen(BatteryColor, s * 0.04f))
                    {
                        g.FillPath(fill, path);
                        g.DrawPath(pen, path);
                    }
                    DrawText(g, "+", BatteryColor, s * 0.3f);
                    break;

                case TileType.Lamp:
                    if (lit)
                    {
                        float glowR = r * (1.9f + 0.2f * (float)Math.Sin(_pulse));
                        for (int i = 4; i >= 1; i--)
                        {
                            float rr = glowR * i / 4f;
                            using (var b = new SolidBrush(Color.FromArgb(35, LampOn)))
                                g.FillEllipse(b, -rr, -rr, rr * 2, rr * 2);
                        }
                    }
                    using (var b = new SolidBrush(lit ? LampOn : Color.FromArgb(60, 60, 50)))
                        g.FillEllipse(b, -r, -r, r * 2, r * 2);
                    using (var pen = new Pen(lit ? Color.White : WireOff, s * 0.03f))
                        g.DrawEllipse(pen, -r, -r, r * 2, r * 2);
                    break;

                case TileType.ShortCircuit:
                    float k = r * 0.9f;
                    Color c = lit && Math.Sin(_pulse * 3) > 0 ? Color.White : DangerColor; // Yanıp söner
                    using (var pen = new Pen(c, s * 0.06f))
                    {
                        g.DrawLine(pen, -k, -k, k, k);
                        g.DrawLine(pen, -k, k, k, -k);
                    }
                    break;

                default: // Kablo birleşim noktası
                    float j = s * 0.09f;
                    using (var b = new SolidBrush(lit ? WireOn : WireOff))
                        g.FillEllipse(b, -j, -j, j * 2, j * 2);
                    break;
            }
        }

        private void DrawTutorial(Graphics g, float s, PointF o)
        {
            RectangleF target = RectangleF.Empty;
            if (_tutorial.HasTarget)
                target = new RectangleF(o.X + _tutorial.X * s, o.Y + _tutorial.Y * s, s, s);

            // 1) Hedef hücre hariç her yeri karart
            using (var region = new Region(ClientRectangle))
            using (var dim = new SolidBrush(Color.FromArgb(185, 0, 0, 0)))
            {
                if (_tutorial.HasTarget) region.Exclude(target);
                g.FillRegion(dim, region);
            }

            // 2) Hedefin etrafında nabız gibi atan çerçeve
            if (_tutorial.HasTarget)
            {
                float grow = 3f + 3f * (float)Math.Sin(_pulse * 2);
                using (var pen = new Pen(WireOn, 3f))
                    g.DrawRectangle(pen, target.X - grow, target.Y - grow,
                                    target.Width + grow * 2, target.Height + grow * 2);
            }

            // 3) Konuşma balonu
            string hint = _tutorial.WaitForRotate ? "Vurgulanan parçaya tıkla" : "Devam etmek için tıkla";
            using (var font = new Font("Segoe UI", Math.Max(14f, s * 0.13f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (var hintFont = new Font("Segoe UI", Math.Max(11f, s * 0.09f), FontStyle.Regular, GraphicsUnit.Pixel))
            {
                float bw = Math.Min(Width - 40, 440);
                SizeF textSize = g.MeasureString(_tutorial.Text, font, (int)(bw - 32));
                float bh = textSize.Height + hintFont.Height + 40;
                float bx = (Width - bw) / 2f;
                float by;
                if (!_tutorial.HasTarget) by = (Height - bh) / 2f;
                else if (target.Bottom + bh + 20 < Height) by = target.Bottom + 16; // Hücrenin altına
                else by = target.Top - bh - 16;                                     // Yer yoksa üstüne
                by = Math.Max(8, by);

                var bubble = new RectangleF(bx, by, bw, bh);
                using (GraphicsPath path = RoundedRect(bubble, 14))
                using (var fill = new SolidBrush(Color.FromArgb(240, 22, 27, 34)))
                using (var pen = new Pen(WireOn, 2f))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(pen, path);
                }
                using (var tb = new SolidBrush(Color.White))
                    g.DrawString(_tutorial.Text, font, tb,
                                 new RectangleF(bx + 16, by + 14, bw - 32, textSize.Height + 4));
                using (var hb = new SolidBrush(LampOn))
                    g.DrawString(hint, hintFont, hb, bx + 16, by + 20 + textSize.Height);
            }
        }

        private static void DrawText(Graphics g, string text, Color c, float size)
        {
            using (var f = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(c))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString(text, f, b, PointF.Empty, sf);
        }

        private static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            float d = Math.Max(radius * 2, 1f);
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}