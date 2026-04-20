using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DiamondLineClipping
{
    public class MainForm : Form
    {
        private readonly PointF[] diamond;                    
        private readonly List<(PointF start, PointF end)> lines = new List<(PointF, PointF)>(); 

        public MainForm()
        {
            this.Text = "Отсечение отрезков прямых — окно в форме ромба (C#)";
            this.Width = 950;
            this.Height = 850;
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.Paint += new PaintEventHandler(this.Form_Paint);

            diamond = new PointF[]
            {
                new PointF(400, 150),  
                new PointF(650, 400),  
                new PointF(400, 650),  
                new PointF(150, 400)   
            };

            lines.Add((new PointF(300, 350), new PointF(500, 450)));
            lines.Add((new PointF(100, 300), new PointF(700, 500)));
            lines.Add((new PointF(50, 100), new PointF(750, 700)));
            lines.Add((new PointF(400, 50), new PointF(400, 750)));
            lines.Add((new PointF(50, 400), new PointF(800, 400)));
            var rand = new Random(42); 
            for (int i = 0; i < 7; i++)
            {
                float x1 = rand.Next(0, 850);
                float y1 = rand.Next(0, 750);
                float x2 = rand.Next(0, 850);
                float y2 = rand.Next(0, 750);
                lines.Add((new PointF(x1, y1), new PointF(x2, y2)));
            }
        }

       
        private bool ClipLineCyrusBeck(PointF p1, PointF p2, PointF[] poly, out PointF clippedStart, out PointF clippedEnd)
        {
            double t0 = 0.0;
            double t1 = 1.0;
            PointF D = new PointF(p2.X - p1.X, p2.Y - p1.Y);

            int n = poly.Length;
            for (int i = 0; i < n; i++)
            {
                PointF A = poly[i];
                PointF B = poly[(i + 1) % n];

                PointF edgeDir = new PointF(B.X - A.X, B.Y - A.Y);
                PointF N = new PointF(-edgeDir.Y, edgeDir.X);

                
                double num = N.X * (p1.X - A.X) + N.Y * (p1.Y - A.Y);   
                double denom = N.X * D.X + N.Y * D.Y;                    

                if (Math.Abs(denom) < 1e-9) 
                {
                    if (num < 0) 
                    {
                        clippedStart = clippedEnd = PointF.Empty;
                        return false;
                    }
                    continue; 
                }

                double t = -num / denom;

                if (denom > 0)      
                    t0 = Math.Max(t0, t);
                else                
                    t1 = Math.Min(t1, t);

                if (t0 > t1)
                {
                    clippedStart = clippedEnd = PointF.Empty;
                    return false;
                }
            }

            if (t0 > t1 || t1 < 0 || t0 > 1)
            {
                clippedStart = clippedEnd = PointF.Empty;
                return false;
            }

            t0 = Math.Max(t0, 0.0);
            t1 = Math.Min(t1, 1.0);

            clippedStart = new PointF(
                (float)(p1.X + t0 * D.X),
                (float)(p1.Y + t0 * D.Y));

            clippedEnd = new PointF(
                (float)(p1.X + t1 * D.X),
                (float)(p1.Y + t1 * D.Y));

            return true;
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            using (Pen diamondPen = new Pen(Color.Blue, 6f))
            {
                g.DrawPolygon(diamondPen, Array.ConvertAll(diamond, p => new Point((int)p.X, (int)p.Y)));
            }

            using (Font font = new Font("Segoe UI", 11, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.Blue))
            {
                g.DrawString("Окно отсечения — ромб", font, brush, 170, 80);
            }

            using (Pen originalPen = new Pen(Color.Gray, 2f) { DashStyle = DashStyle.Dash })
            using (Pen clippedPen = new Pen(Color.Red, 4f))
            {
                foreach (var (start, end) in lines)
                {
                    g.DrawLine(originalPen, start, end);

                    if (ClipLineCyrusBeck(start, end, diamond, out PointF cStart, out PointF cEnd))
                    {
                        g.DrawLine(clippedPen, cStart, cEnd);
                    }
                }
            }

            using (Font legendFont = new Font("Consolas", 10))
            using (SolidBrush textBrush = new SolidBrush(Color.DarkGray))
            {
                g.DrawString("— — — исходный отрезок", legendFont, textBrush, 720, 30);
                g.DrawString("———— видимая часть (после отсечения)", legendFont, textBrush, 720, 55);


            }

            g.FillEllipse(Brushes.Orange, 400 - 6, 400 - 6, 12, 12);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}