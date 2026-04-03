using System.Windows;

namespace FigureLib.Shapes
{
    public class Square : Rectangle
    {
        public Square(int coordX, int coordY, int width) : base(coordX, coordY, width, width)
        {
        }
    }
}