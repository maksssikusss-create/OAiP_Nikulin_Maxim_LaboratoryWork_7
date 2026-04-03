using System.Windows;
using System.Windows.Media;

using FigureLib.Base;
using FigureLib.Tools;

namespace FigureLib.Shapes
{
    public class Polygon : Figure
    {
        public Point[] Points { get; set; }

        public Polygon(int pointCount)
        {
            Points = new Point[pointCount];
        }

        public override void Draw(DrawingContext drawingContext)
        {
            StreamGeometry g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                if (Points != null && Points.Length > 0)
                {
                    ctx.BeginFigure(Points[0], true, true);
                    ctx.PolyLineTo(Points, true, false);
                }
            }
            drawingContext.DrawGeometry(null, Init.Pen, g);
        }

        public override void MoveTo(int deltaX, int deltaY)
        {
            if (Init.DrawingImage != null)
            {
                double canvasWidth = Init.DrawingImage.ActualWidth;
                double canvasHeight = Init.DrawingImage.ActualHeight;

                foreach (var point in Points)
                {
                    double newX = point.X + deltaX;
                    double newY = point.Y + deltaY;

                    if (newX < 0 || newX > canvasWidth ||
                        newY < 0 || newY > canvasHeight)
                    {
                        return;
                    }
                }

                for (int i = 0; i < Points.Length; i++)
                {
                    Points[i] = new Point(Points[i].X + deltaX, Points[i].Y + deltaY);
                }
                X += deltaX;
                Y += deltaY;
            }
        }
    }
}