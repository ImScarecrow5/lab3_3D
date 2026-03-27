using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        private int _width;
        private int _height;
        private Bitmap _fractal;
        private Graphics _graph;
        private Random _rand = new Random();

        public Form1()
        {
            InitializeComponent();
            _width = FractalPictureBox.Width;
            _height = FractalPictureBox.Height;
        }

        private void TriangleButton_Click(object sender, EventArgs e)
        {
            _fractal = new Bitmap(_width, _height);
            _graph = Graphics.FromImage(_fractal);
            _graph.Clear(Color.White);

            PointF[] vertices = new PointF[3];
            vertices[0] = new PointF(_width / 2f, 30);
            vertices[1] = new PointF(30, _height - 30);
            vertices[2] = new PointF(_width - 30, _height - 30);

            PointF current = new PointF(_width / 2f, _height / 2f);

            for (int i = 0; i < 50000; i++)
            {
                int v = _rand.Next(3);
                current = new PointF(
                    (current.X + vertices[v].X) / 2,
                    (current.Y + vertices[v].Y) / 2
                );

                if (i > 100)
                {
                    _graph.DrawRectangle(Pens.BlueViolet, current.X, current.Y, 1, 1);
                }
            }

            FractalPictureBox.BackgroundImage = _fractal;
        }

        private void CarpetButton_Click(object sender, EventArgs e)
        {
            _fractal = new Bitmap(_width, _height);
            _graph = Graphics.FromImage(_fractal);
            _graph.Clear(Color.White);

            int size = Math.Min(_width, _height) - 100;
            int startX = (_width - size) / 2;
            int startY = (_height - size) / 2;

            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    if (IsCarpetPoint(x, y))
                    {
                        _graph.FillRectangle(Brushes.OrangeRed, startX + x, startY + y, 1, 1);
                    }
                }
            }

            FractalPictureBox.BackgroundImage = _fractal;
        }

        private bool IsCarpetPoint(int x, int y)
        {
            while (x > 0 || y > 0)
            {
                if (x % 3 == 1 && y % 3 == 1) return false;
                x /= 3;
                y /= 3;
            }
            return true;
        }
    }
}