using FigureLib.Base;

namespace FigureLib.Shapes
{
    public class Circle : Ellipse
    {
        public Circle(int x, int y, int radius) : base(x, y, radius * 2, radius * 2)
        {
        }
    }
}