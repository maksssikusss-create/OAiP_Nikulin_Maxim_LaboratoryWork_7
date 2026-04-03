using System.Windows.Media;

namespace FigureLib.Base
{
    public abstract class Figure
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public abstract void Draw(DrawingContext drawingContext);
        public abstract void MoveTo(int deltaX, int deltaY);
    }
}