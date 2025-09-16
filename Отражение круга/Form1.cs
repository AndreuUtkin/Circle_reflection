using Microsoft.VisualBasic;
using System;
using System.Drawing;
using System.Timers;
using System.Windows.Forms;
namespace Отражение_круга
{
    public partial class Form1 : Form
    {
        private PointF center; // Точка, к которой рисуем перпендикуляр
        private float k; // Угловой коэффициент линии
        private float b; // Свободный член
        private PointF reCenter;
        private PointF Eye;
        private int radius;
        private System.Timers.Timer timer;
        bool moving;
        PointF[] line;
        public Form1()
        {
            InitializeComponent();
            line = new PointF[2];
            line[0] = new PointF(100, 100);
            line[1] = new PointF(500, 500);
            center = new PointF(400, 200); // Пример точки
            Eye = new PointF(500, 350);
            k = 1; // Угловой коэффициент
            b = 50; // Свободный член
            this.Height = 800;
            this.Width = 900;
            this.DoubleBuffered = true; // Для уменьшения мерцания
                                        //this.Paint += new PaintEventHandler(DrawPolygon);
                                        // this.MouseClick += new MouseEventHandler(Form1_MouseClick);
            this.MouseDown += new MouseEventHandler(Form1_MouseDown);
            this.MouseUp += new MouseEventHandler(Form1_MouseUp);
            this.MouseMove += new MouseEventHandler(Form1_MouseMove);
            timer = new System.Timers.Timer(100); // Изменение угла каждые 100 миллисекунд
            timer.Elapsed += OnTimedEvent;
            timer.Start();


        }
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                moving = true;
            }
        }
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            moving = false;
        }
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (moving)
            {
                double dEye = Math.Sqrt((e.X - Eye.X) * (e.X - Eye.X) + (e.Y - Eye.Y) * (e.Y - Eye.Y));
                double dCircle = Math.Sqrt((e.X - center.X) * (e.X - center.X) + (e.Y - center.Y) * (e.Y - center.Y));
                double dd = Math.Sqrt((Eye.X - center.X) * (Eye.X - center.X) + (Eye.Y - center.Y) * (Eye.Y - center.Y));
                if (dd < radius)
                {
                    Eye = new Point(e.X + 50, e.Y + 50);
                }
                else if (dEye < 60)
                {
                    Eye = new Point(e.X, e.Y);
                }
                else if (dCircle < radius)
                {
                    center = new Point(e.X, e.Y);
                }
                double d1 = Math.Sqrt((e.X - line[0].X) * (e.X - line[0].X) + (e.Y - line[0].Y) * (e.Y - line[0].Y));
                double d2 = Math.Sqrt((e.X - line[1].X) * (e.X - line[1].X) + (e.Y - line[1].Y) * (e.Y - line[1].Y));
                if (d1 < 5)
                {
                    line[0] = new Point(e.X, e.Y);
                    double kd = ((double)line[1].Y - (double)line[0].Y) / ((double)line[1].X - (double)line[0].X);
                    double kb = -((double)line[0].X * (double)line[1].Y - (double)line[1].X * (double)line[0].Y) / ((double)line[1].X - (double)line[0].X);
                    this.k = (float)kd;
                    b = (float)kb;



                }
                else if (d2 < 5)
                {
                    line[1] = new Point(e.X, e.Y);
                    double kd = ((double)line[1].Y - (double)line[0].Y) / ((double)line[1].X - (double)line[0].X);
                    double kb = -((double)line[0].X * (double)line[1].Y - (double)line[1].X * (double)line[0].Y) / ((double)line[1].X - (double)line[0].X);
                    this.k = (float)kd;
                    b = (float)kb;


                }
            }
        }
        private void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            this.Invalidate(); // Перерисовываем форму
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            double kd = ((double)line[1].Y - (double)line[0].Y) / ((double)line[1].X - (double)line[0].X);
            double kb = -((double)line[0].X * (double)line[1].Y - (double)line[1].X * (double)line[0].Y) / ((double)line[1].X - (double)line[0].X);
            this.k = (float)kd;
            b = (float)kb;
            DrawLine(e.Graphics);
            DrawPoint(e.Graphics, line[0]);
            DrawPoint(e.Graphics, line[1]);
            PointF intersection1 = DrawPerpendicular(e.Graphics, center);
            DrawEye(e.Graphics, Eye);
            DrawCircle(e.Graphics, center);
            double EyY = k * Eye.X + b;
            double ceY = k * center.X + b;
            double dx = intersection1.X - center.X;
            double dy = intersection1.Y - center.Y;
            double d = Math.Sqrt(dx * dx + dy * dy); // Расстояние до внешней точки
            if (d > radius)
            {
                if ((EyY < Eye.Y && ceY < center.Y) || (EyY > Eye.Y && ceY > center.Y))
                {
                    //DrawPoint(e.Graphics,(PointF)intersection1);
                    DrawPoint(e.Graphics, center);
                    radius = trackBar1.Value;
                    reCenter = ReflectedPoint(center, intersection1);
                    // DrawPoint(e.Graphics, reCenter);

                    DrawPunCircle(e.Graphics, reCenter);
                    //DrawEye(e.Graphics, Eye);
                    PointF A;
                    PointF B;
                    (A, B) = DrawTangents(Eye, reCenter, radius);
                    DrawPunLine(e.Graphics, A, Eye);
                    DrawPunLine(e.Graphics, B, Eye);
                    //******Определение максимального x****************
                    PointF buf;
                    if (A.X > B.X)
                    {
                        buf = A;
                        A = B; B = buf;
                    }
                    PointF col1 = Collision(Eye, A);
                    //DrawPoint(e.Graphics, col1);
                    PointF col2 = Collision(Eye, B);
                    //DrawPoint(e.Graphics, col2);
                    DrawLine(e.Graphics, Eye, col1);
                    DrawLine(e.Graphics, Eye, col2);
                    PointF tan1;
                    PointF tan2;
                    PointF tan3;
                    PointF tan4;
                    (tan1, tan2) = DrawTangents(col1, center, radius);
                    (tan3, tan4) = DrawTangents(col2, center, radius);
                    if (SegmentIntersection.DoSegmentsNotIntersect(col1, tan1, col2, tan4))
                    {
                        DrawLine(e.Graphics, col1, tan1);
                        DrawLine(e.Graphics, col2, tan4);
                    }
                    else if (SegmentIntersection.DoSegmentsNotIntersect(col1, tan2, col2, tan3))
                    {
                        DrawLine(e.Graphics, col1, tan2);
                        DrawLine(e.Graphics, col2, tan3);
                    }
                }
            }
        }
        private bool ifCollision(PointF A1, PointF A2, PointF B1, PointF B2)
        {
            double k1 = ((double)A1.Y - (double)A2.Y) / ((double)A1.X - (double)A2.X);
            double b1 = -((double)A2.X * (double)A1.Y - (double)A1.X * (double)A2.Y) / ((double)A1.X - (double)A2.X);
            double k2 = ((double)B1.Y - (double)B2.Y) / ((double)B1.X - (double)B2.X);
            double b2 = -((double)B2.X * (double)B1.Y - (double)B1.X * (double)B2.Y) / ((double)B1.X - (double)B2.X);
            if (A1.X < A2.X)
            {
                for (int i = (int)A1.X; i < (int)A2.X; i++)
                {
                    int y1 = (int)k1 * i + (int)b1;
                    int y2 = (int)k2 * i + (int)b2;
                    if (y1 == y2)
                    {
                        return true;
                    }
                }
            }
            else
            {
                for (int i = (int)A2.X; i < (int)A1.X; i++)
                {
                    int y1 = (int)k1 * i + (int)b1;
                    int y2 = (int)k2 * i + (int)b2;
                    if (y1 == y2)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        private PointF Collision(PointF A, PointF B)
        {
            double kd = ((double)A.Y - (double)B.Y) / ((double)A.X - (double)B.X);
            double kb = -((double)B.X * (double)A.Y - (double)A.X * (double)B.Y) / ((double)A.X - (double)B.X);
            double x = (kb - b) / (k - kd);
            double y = k * x + b;
            return new PointF((float)x, (float)y);
        }
        private (PointF, PointF) DrawTangents(PointF point, PointF center, int radius)
        {
            // Вычисляем вектор от центра окружности до внешней точки
            double dx = point.X - center.X;
            double dy = point.Y - center.Y;
            double d = Math.Sqrt(dx * dx + dy * dy); // Расстояние до внешней точки



            // Вычисляем угол между вектором и горизонталью
            double len = Math.Sqrt(d * d - radius * radius); // Длина касательной

            // Угол между радиусом и касательной
            double angle = Math.Atan2(dy, dx);

            // Вычисляем координаты точек касания
            double touchX1 = center.X + radius * Math.Cos(angle + Math.Acos(radius / d));
            double touchY1 = center.Y + radius * Math.Sin(angle + Math.Acos(radius / d));

            double touchX2 = center.X + radius * Math.Cos(angle - Math.Acos(radius / d));
            double touchY2 = center.Y + radius * Math.Sin(angle - Math.Acos(radius / d));
            PointF A = new PointF((float)touchX1, (float)touchY1);
            PointF B = new PointF((float)touchX2, (float)touchY2);
            // Рисуем касательные
            return (A, B);
        }
        private (PointF, PointF) ParaCirc(PointF center, int radius)
        {
            int newb = (int)center.Y - (int)(k * center.X);
            int x1 = (int)center.X + radius;
            int x2 = (int)center.X - radius;
            int y1 = (int)(k * x1) + newb;
            int y2 = (int)(k * x2) + newb;
            PointF A = new PointF(x1, y1);
            PointF B = new PointF(x2, y2);
            return (A, B);

        }
        private PointF ReflectedPoint(PointF point, PointF intersection)
        {
            double kd = ((double)intersection.Y - (double)point.Y) / ((double)intersection.X - (double)point.X);
            double kb = -((double)point.X * (double)intersection.Y - (double)intersection.X * (double)point.Y) / ((double)intersection.X - (double)point.X);
            double difference = intersection.X - point.X;
            PointF newP;
            if (difference > 0)
            {
                double newX = intersection.X + difference;
                double newY = kd * newX + kb;
                newP = new PointF((float)newX, (float)newY);
            }
            else
            {
                double newX = intersection.X + difference;
                double newY = kd * newX + kb;
                newP = new PointF((float)newX, (float)newY);
            }
            return newP;
        }
        private void DrawLine(Graphics graphics)
        {
            // Рисуем линию y = kx + b
            Pen pen = new Pen(Color.DarkBlue);
            pen.Width = 2;
            int x1 = 0;
            int y1 = (int)(k * x1 + b);
            int x2 = this.ClientSize.Width;
            int y2 = (int)(k * x2 + b);
            graphics.DrawLine(pen, x1, y1, x2, y2);
        }
        private void DrawPunLine(Graphics graphics, PointF p1, PointF p2)
        {
            // Рисуем линию y = kx + b
            Pen pen = new Pen(Color.Black);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            pen.Width = 2;
            int x1 = (int)p1.X;
            int y1 = (int)p1.Y;
            int x2 = (int)p2.X;
            int y2 = (int)p2.Y;
            graphics.DrawLine(pen, x1, y1, x2, y2);
        }
        private void DrawEye(Graphics graphics, PointF center)
        {
            int size = 50;
            center.X -= size;
            center.Y -= size;
            // Рисуем белок глаза
            graphics.FillEllipse(Brushes.Khaki, center.X, center.Y, size * 2, size * 2);

            // Рисуем радужку
            graphics.FillEllipse(Brushes.Blue, (float)(center.X + 0.6 * size), (float)(center.Y + 0.6 * size), (float)(0.8 * size), (float)(0.8 * size));

            // Рисуем зрачок
            graphics.FillEllipse(Brushes.Black, (float)(center.X + 0.9 * size), (float)(center.Y + 0.9 * size), (float)(0.2 * size), (float)(0.2 * size));



            // Можно добавить текст, если нужно
            //graphics.DrawString("Глаз", new Font("Arial", 16), Brushes.Black, new Point(170, 50));
        }
        private void DrawLine(Graphics graphics, PointF p1, PointF p2)
        {
            Pen pen = new Pen(Color.Black);
            //pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            pen.Width = 2;
            // Рисуем линию y = kx + b
            int x1 = (int)p1.X;
            int y1 = (int)p1.Y;
            int x2 = (int)p2.X;
            int y2 = (int)p2.Y;
            graphics.DrawLine(pen, x1, y1, x2, y2);
        }
        private void DrawRedLine(Graphics graphics, PointF p1, PointF p2)
        {
            Pen pen = new Pen(Color.Red);
            //pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            pen.Width = 2;
            // Рисуем линию y = kx + b
            int x1 = (int)p1.X;
            int y1 = (int)p1.Y;
            int x2 = (int)p2.X;
            int y2 = (int)p2.Y;
            graphics.DrawLine(pen, x1, y1, x2, y2);
        }
        private void DrawCircle(Graphics graphics, PointF center)
        {
            Pen pen = new Pen(Color.Blue);
            pen.Width = 3;
            int centerX = (int)center.X;
            int centerY = (int)center.Y;

            // Находим радиус (расстояние от центра до одной из точек)
            float radius = this.radius;

            // Рисуем круг
            graphics.DrawEllipse(pen, centerX - radius, centerY - radius, radius * 2, radius * 2);


        }
        private void DrawPunCircle(Graphics graphics, PointF center)
        {
            int centerX = (int)center.X;
            int centerY = (int)center.Y;
            Pen pen = new Pen(Color.Black);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            pen.Width = 2;

            // Находим радиус (расстояние от центра до одной из точек)
            float radius = this.radius;

            // Рисуем круг
            graphics.DrawEllipse(pen, centerX - radius, centerY - radius, radius * 2, radius * 2);

        }
        private (PointF, PointF) PerpendicularPs(PointF Eye, PointF center)
        {
            double kd = ((double)Eye.Y - (double)center.Y) / ((double)Eye.X - (double)center.X);
            double kb = -((double)center.X * (double)Eye.Y - (double)Eye.X * (double)center.Y) / ((double)Eye.X - (double)center.X);
            double kPerpendicular = -1 / kd;
            int newb = (int)center.Y - (int)(kPerpendicular * center.X);
            int x1 = (int)center.X + 84;
            int x2 = (int)center.X - 84;
            int y1 = (int)(kPerpendicular * x1) + (int)newb;
            int y2 = (int)(kPerpendicular * x2) + (int)newb;
            PointF A = new PointF(x1, y1);
            PointF B = new PointF(x2, y2);
            return (A, B);

        }
        private void DrawPoint(Graphics graphics, PointF point)
        {
            graphics.FillEllipse(Brushes.Red, point.X - 5, point.Y - 5, 10, 10);
        }
        private PointF DrawPerpendicular(Graphics graphics, PointF point)
        {
            //// Находим пересечение перпендикуляра и линии
            //float x = (point.Y - b + k * point.X) / (k + 1 / k);
            //float y = k * x + b;
            //PointF intersection = new PointF(x, y);

            //return intersection;
            double newk = -1 / k;
            double newb = point.Y - newk * point.X;
            double x = (newb - b) / (k - newk);
            double y = k * x + b;
            return new PointF((float)x, (float)y);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            this.radius = trackBar1.Value;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            line[0] = new PointF(100, 100);
            line[1] = new PointF(500, 500);
            center = new PointF(400, 200); // Пример точки
            Eye = new PointF(500, 350);
            k = 1; // Угловой коэффициент
            b = 50; // Свободный член
            radius = 50;
            trackBar1.Value= radius;
        }
    }
    public class SegmentIntersection
    {
        public static bool DoSegmentsNotIntersect(PointF p1, PointF p2, PointF p3, PointF p4)
        {
            return !DoSegmentsIntersect(p1, p2, p3, p4);
        }

        private static bool DoSegmentsIntersect(PointF p1, PointF p2, PointF p3, PointF p4)
        {
            // Используем детерминант для проверки ориентации
            int o1 = GetOrientation(p1, p2, p3);
            int o2 = GetOrientation(p1, p2, p4);
            int o3 = GetOrientation(p3, p4, p1);
            int o4 = GetOrientation(p3, p4, p2);

            // Общий случай
            if (o1 != o2 && o3 != o4)
                return true;

            // Случай, когда точки коллинеарны
            if (o1 == 0 && OnSegment(p1, p3, p2)) return true;
            if (o2 == 0 && OnSegment(p1, p4, p2)) return true;
            if (o3 == 0 && OnSegment(p3, p1, p4)) return true;
            if (o4 == 0 && OnSegment(p3, p2, p4)) return true;

            return false; // Не пересекаются
        }

        private static int GetOrientation(PointF p, PointF q, PointF r)
        {
            double val = (q.Y - p.Y) * (r.X - q.X) - (q.X - p.X) * (r.Y - q.Y);
            if (val == 0) return 0; // Коллинеарные
            return (val > 0) ? 1 : 2; // 1 - по часовой стрелке, 2 - против часовой стрелки
        }

        private static bool OnSegment(PointF p, PointF q, PointF r)
        {
            return q.X <= Math.Max(p.X, r.X) && q.X >= Math.Min(p.X, r.X) &&
                   q.Y <= Math.Max(p.Y, r.Y) && q.Y >= Math.Min(p.Y, r.Y);
        }
    }
}
