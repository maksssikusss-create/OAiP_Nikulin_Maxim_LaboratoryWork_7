using System.Windows;
using System.Windows.Media;

using FigureLib.Base;
using FigureLib.Tools;

namespace FigureLib.Shapes
{
    public class Ellipse : Figure
    {
        public Ellipse(int x, int y, int w, int h)
        {
            X = x;
            Y = y;
            Width = w;
            Height = h;
        }

        public override void Draw(DrawingContext drawingContext)
        {
            double centerX = X + Width / 2.0;
            double centerY = Y + Height / 2.0;
            double radiusX = Width / 2.0;
            double radiusY = Height / 2.0;

            drawingContext.DrawEllipse(null, Init.Pen, new Point(centerX, centerY), radiusX, radiusY);
        }

        public override void MoveTo(int deltaX, int deltaY)
        {
            if (Init.DrawingImage != null)
            {
                double canvasWidth = Init.DrawingImage.ActualWidth;
                double canvasHeight = Init.DrawingImage.ActualHeight;

                int newX = X + deltaX;
                int newY = Y + deltaY;

                if (newX >= 0 &&
                    newY >= 0 &&
                    newX + Width <= canvasWidth &&
                    newY + Height <= canvasHeight)
                {
                    X = newX;
                    Y = newY;
                }
            }
        }
    }
}