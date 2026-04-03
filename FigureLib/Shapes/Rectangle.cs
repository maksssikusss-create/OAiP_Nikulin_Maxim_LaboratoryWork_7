using System.Windows;
using System.Windows.Media;

using FigureLib.Base;
using FigureLib.Tools;

namespace FigureLib.Shapes
{
    public class Rectangle : Figure
    {
        public Rectangle(int x, int y, int w, int h)
        {
            X = x;
            Y = y;
            Width = w;
            Height = h;
        }

        public Rectangle()
        {
            X = 0;
            Y = 0;
            Width = 0;
            Height = 0;
        }

        public override void Draw(DrawingContext drawingContext)
        {
            var rect = new Rect(X, Y, Width, Height);
            drawingContext.DrawRectangle(null, Init.Pen, rect);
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