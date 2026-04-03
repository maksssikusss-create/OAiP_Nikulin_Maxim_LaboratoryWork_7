using System.Windows;
using System.Windows.Media;

using FigureLib.Base;
using FigureLib.Tools;

namespace FigureLib.Shapes
{
    public class Truck : Figure
    {
        private readonly Rectangle _cargoBody;
        private readonly Rectangle _cabin;
        private readonly Rectangle _window;
        private readonly Rectangle _cabinBack;
        private readonly Circle _wheelFront;
        private readonly Circle _wheelBack;
        private readonly Circle _cargoCircle1;
        private readonly Circle _cargoCircle2;
        private readonly Circle _cargoCircle3;

        private Point[] _cargoCoverPoints;
        private Point[] _frontConePoints;

        private readonly Pen _blackPen = new Pen(Brushes.Black, 2);

        private int _cargoBodyOffsetX, _cargoBodyOffsetY;
        private int _cabinOffsetX, _cabinOffsetY;
        private int _windowOffsetX, _windowOffsetY;
        private int _cabinBackOffsetX, _cabinBackOffsetY;
        private int _wheelBackOffsetX, _wheelBackOffsetY;
        private int _wheelFrontOffsetX, _wheelFrontOffsetY;
        private int _cargoCircle1OffsetX, _cargoCircle1OffsetY;
        private int _cargoCircle2OffsetX, _cargoCircle2OffsetY;
        private int _cargoCircle3OffsetX, _cargoCircle3OffsetY;

        private int _bodyHeight;
        private int _cabinHeight;
        private int _cargoWidth;
        private int _cabinWidth;
        private int _wheelRadius;
        private int _squareSize;

        public Truck(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;

            _cargoWidth = Width / 2;
            _cabinWidth = Width / 3;
            _bodyHeight = Height / 3;
            _cabinHeight = Height * 2 / 3;
            _wheelRadius = Height / 6;
            _squareSize = _cabinWidth / 3;

            _cargoBodyOffsetX = 0;
            _cargoBodyOffsetY = _bodyHeight;

            _cargoCoverPoints = new Point[]
            {
                new Point(0, _bodyHeight),
                new Point(_cargoWidth, _bodyHeight),
                new Point(_cargoWidth / 2, 0)
            };

            _cabinOffsetX = _cargoWidth;
            _cabinOffsetY = 0;

            _windowOffsetX = _cabinOffsetX + 10;
            _windowOffsetY = 15;

            _cabinBackOffsetX = _cabinOffsetX + _cabinWidth;
            _cabinBackOffsetY = _bodyHeight + 10;

            int coneBaseX = _cabinBackOffsetX + _squareSize;
            int coneCenterY = _cabinBackOffsetY + _squareSize / 2;
            int coneHeight = _squareSize;

            _frontConePoints = new Point[]
            {
                new Point(coneBaseX, coneCenterY - coneHeight / 2),
                new Point(coneBaseX, coneCenterY + coneHeight / 2),
                new Point(coneBaseX + coneHeight, coneCenterY)
            };

            _wheelBackOffsetX = _cargoWidth / 3;
            _wheelBackOffsetY = Height - _wheelRadius - 5;

            _wheelFrontOffsetX = _cabinOffsetX + _cabinWidth / 2;
            _wheelFrontOffsetY = Height - _wheelRadius - 5;

            int circleRadius = _bodyHeight / 6;
            int circleY = _bodyHeight + 35;
            int spacing = _cargoWidth / 4;
            _cargoCircle1OffsetX = spacing;
            _cargoCircle1OffsetY = circleY;
            _cargoCircle2OffsetX = spacing * 2;
            _cargoCircle2OffsetY = circleY;
            _cargoCircle3OffsetX = spacing * 3;
            _cargoCircle3OffsetY = circleY;

            _cargoBody = new Rectangle(_cargoBodyOffsetX, _cargoBodyOffsetY, _cargoWidth, _bodyHeight);
            _cabin = new Rectangle(_cabinOffsetX, _cabinOffsetY, _cabinWidth, _cabinHeight);
            _window = new Rectangle(_windowOffsetX, _windowOffsetY, _cabinWidth / 2, _bodyHeight / 2);
            _cabinBack = new Rectangle(_cabinBackOffsetX, _cabinBackOffsetY, _squareSize, _squareSize);
            _wheelBack = new Circle(_wheelBackOffsetX, _wheelBackOffsetY, _wheelRadius);
            _wheelFront = new Circle(_wheelFrontOffsetX, _wheelFrontOffsetY, _wheelRadius);

            _cargoCircle1 = new Circle(_cargoCircle1OffsetX, _cargoCircle1OffsetY, circleRadius);
            _cargoCircle2 = new Circle(_cargoCircle2OffsetX, _cargoCircle2OffsetY, circleRadius);
            _cargoCircle3 = new Circle(_cargoCircle3OffsetX, _cargoCircle3OffsetY, circleRadius);
        }

        public override void Draw(DrawingContext drawingContext)
        {
            // Кузов
            Rect cargoRect = new Rect(X + _cargoBodyOffsetX, Y + _cargoBodyOffsetY, _cargoBody.Width, _cargoBody.Height);
            drawingContext.DrawRectangle(Brushes.Gray, _blackPen, cargoRect);

            // Крыша
            StreamGeometry coverGeometry = new StreamGeometry();
            using (var ctx = coverGeometry.Open())
            {
                ctx.BeginFigure(new Point(X + _cargoCoverPoints[0].X, Y + _cargoCoverPoints[0].Y), true, true);
                ctx.PolyLineTo(new Point[]
                {
                    new Point(X + _cargoCoverPoints[1].X, Y + _cargoCoverPoints[1].Y),
                    new Point(X + _cargoCoverPoints[2].X, Y + _cargoCoverPoints[2].Y)
                }, true, false);
            }
            drawingContext.DrawGeometry(Brushes.Beige, _blackPen, coverGeometry);

            // Кабина
            Rect cabinRect = new Rect(X + _cabinOffsetX, Y + _cabinOffsetY, _cabin.Width, _cabin.Height);
            drawingContext.DrawRectangle(Brushes.SteelBlue, _blackPen, cabinRect);

            // Окно
            Rect windowRect = new Rect(X + _windowOffsetX, Y + _windowOffsetY, _window.Width, _window.Height);
            drawingContext.DrawRectangle(Brushes.LightBlue, _blackPen, windowRect);

            // Задняя часть
            Rect cabinBackRect = new Rect(X + _cabinBackOffsetX, Y + _cabinBackOffsetY, _cabinBack.Width, _cabinBack.Height);
            drawingContext.DrawRectangle(Brushes.SteelBlue, _blackPen, cabinBackRect);

            // Конус
            StreamGeometry coneGeometry = new StreamGeometry();
            using (var ctx = coneGeometry.Open())
            {
                ctx.BeginFigure(new Point(X + _frontConePoints[0].X, Y + _frontConePoints[0].Y), true, true);
                ctx.PolyLineTo(new Point[]
                {
                    new Point(X + _frontConePoints[1].X, Y + _frontConePoints[1].Y),
                    new Point(X + _frontConePoints[2].X, Y + _frontConePoints[2].Y)
                }, true, false);
            }
            drawingContext.DrawGeometry(Brushes.Black, _blackPen, coneGeometry);

            // Колёса
            DrawFilledCircle(drawingContext, X + _wheelBackOffsetX, Y + _wheelBackOffsetY, _wheelBack.Width / 2);
            DrawFilledCircle(drawingContext, X + _wheelFrontOffsetX, Y + _wheelFrontOffsetY, _wheelFront.Width / 2);

            // Круги на кузове
            DrawFilledCircle(drawingContext, X + _cargoCircle1OffsetX, Y + _cargoCircle1OffsetY, _cargoCircle1.Width / 2);
            DrawFilledCircle(drawingContext, X + _cargoCircle2OffsetX, Y + _cargoCircle2OffsetY, _cargoCircle2.Width / 2);
            DrawFilledCircle(drawingContext, X + _cargoCircle3OffsetX, Y + _cargoCircle3OffsetY, _cargoCircle3.Width / 2);
        }

        public override void MoveTo(int deltaX, int deltaY)
        {
            if (Init.DrawingImage == null)
                return;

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

        private void DrawFilledCircle(DrawingContext dc, int centerX, int centerY, int radius)
        {
            dc.DrawEllipse(Brushes.Black, new Pen(Brushes.Black, 1), new Point(centerX, centerY), radius, radius);
        }
    }
}