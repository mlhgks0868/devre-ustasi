using System;
using System.Windows.Forms;
using DevreUstasi.Core.Models;
using DevreUstasi.WinForms.Controls;

namespace DevreUstasi.WinForms
{
    public partial class Form1 : Form
    {
        private readonly BoardControl _boardControl = new BoardControl();

        public Form1()
        {
            InitializeComponent();
            Text = "Devre Ustası - Test";
            ClientSize = new System.Drawing.Size(600, 600);
            _boardControl.Dock = DockStyle.Fill;
            Controls.Add(_boardControl);

            _boardControl.TileRotated += (s, e) => Text = "Devre Ustası - Hamle: " + _boardControl.Moves;
            _boardControl.ShortCircuit += (s, e) => Text = "KISA DEVRE!";
            _boardControl.Solved += (s, e) =>
                MessageBox.Show("Lamba yandı! Hamle: " + _boardControl.Moves);

            _boardControl.LoadBoard(Board.FromLevel(TestLevel()));
        }

        private static LevelDefinition TestLevel()
        {
            var lv = new LevelDefinition { Id = 0, Name = "Test", Width = 5, Height = 5 };
            void Add(int x, int y, TileType t, int rot) =>
                lv.Tiles.Add(new TilePlacement { X = x, Y = y, Type = t, Rotation = rot });

            // Çözüm yolu (karışık başlangıç dönüşleriyle)
            Add(0, 0, TileType.Battery, 0);
            Add(1, 0, TileType.Straight, 0);
            Add(2, 0, TileType.Corner, 0);
            Add(2, 1, TileType.Straight, 1);
            Add(2, 2, TileType.Corner, 1);
            Add(3, 2, TileType.TJunction, 0);
            Add(4, 2, TileType.Lamp, 0);
            // Şaşırtmacalar
            Add(1, 1, TileType.TJunction, 0);
            Add(3, 1, TileType.ShortCircuit, 0);
            Add(1, 3, TileType.Corner, 2);
            Add(3, 3, TileType.Straight, 1);
            return lv;
        }
    }
}