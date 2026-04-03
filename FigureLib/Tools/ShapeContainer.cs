using System.Collections.Generic;

using FigureLib.Base;

namespace FigureLib.Tools
{
    public class ShapeContainer
    {
        public static List<Figure> FigureList { get; set; }

        public ShapeContainer()
        {
            FigureList = new List<Figure>();
        }

        public static void AddFigure(Figure figure)
        {
            FigureList.Add(figure);
        }

        public static void RemoveFigure(Figure figure)
        {
            FigureList.Remove(figure);
        }
    }
}