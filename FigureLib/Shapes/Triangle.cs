using System.Windows;
using System.Windows.Media;

using FigureLib.Base;
using FigureLib.Tools;

namespace FigureLib.Shapes
{
    public class Triangle : Polygon
    {
        public Triangle(int x, int y, int width, int height)
            : base(3)
        {
            Points = new Point[]
            {
                new Point(x + width / 2, y),
                new Point(x, y + height),
                new Point(x + width, y + height)
            };

            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
        public bool FitsOnCanvas()
        {
            if (Init.DrawingImage == null || Points == null)
                return false;

            double canvasWidth = Init.DrawingImage.ActualWidth;
            double canvasHeight = Init.DrawingImage.ActualHeight;

            foreach (var point in Points)
            {
                if (point.X < 0 || point.X > canvasWidth ||
                    point.Y < 0 || point.Y > canvasHeight)
                {
                    return false;
                }
            }

            return true;
        }
        //public override void MoveTo(int deltaX, int deltaY)
        //{
        //    if (Init.DrawingImage == null)
        //        return;

        //    double canvasWidth = Init.DrawingImage.ActualWidth;
        //    double canvasHeight = Init.DrawingImage.ActualHeight;

        //    foreach (var point in Points)
        //    {
        //        double newX = point.X + deltaX;
        //        double newY = point.Y + deltaY;

        //        if (newX < 0 || newX > canvasWidth ||
        //            newY < 0 || newY > canvasHeight)
        //        {
        //            return;
        //        }
        //    }

        //    for (int i = 0; i < Points.Length; i++)
        //    {
        //        Points[i] = new Point(Points[i].X + deltaX, Points[i].Y + deltaY);
        //    }
        //    X += deltaX;
        //    Y += deltaY;
        //}
    }
}