using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using FigureLib.Base;
using FigureLib.Shapes;
using FigureLib.Tools;

namespace OAiP_Nikulin_Maxim_LaboratoryWork_7
{
    public partial class MainWindow : Window
    {
        private RenderTargetBitmap _renderTarget;
        private Polygon _currentPolygon;
        private int _currentPoint = 0;

        private Figure _selectedFigure = null;
        private bool _isDragging = false;
        private Point _startDragPoint;

        private double _canvasWidth = 800;
        private double _canvasHeight = 600;

        private Pen _selectionPen = new Pen(Brushes.Red, 3);

        public MainWindow()
        {
            InitializeComponent();
            new ShapeContainer(); 
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Init.DrawingImage = DrawingImage;

            int width = (int)DrawingImage.ActualWidth;
            int height = (int)DrawingImage.ActualHeight;

            if (width <= 0) width = 800;
            if (height <= 0) height = 600;

            _canvasWidth = width;
            _canvasHeight = height;

            System.Diagnostics.Debug.WriteLine($"Холст: {width}x{height}");

            _renderTarget = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            DrawingImage.Source = _renderTarget;
        }

        private void Redraw()
        {
            if (_renderTarget == null) return;

            DrawingVisual drawingVisual = new DrawingVisual();
            using (var dc = drawingVisual.RenderOpen())
            {
                foreach (var figure in ShapeContainer.FigureList)
                {
                    figure.Draw(dc);
                    if (figure == _selectedFigure)
                    {
                        DrawSelectionBorder(dc, figure);
                    }
                }
            }

            _renderTarget.Clear();
            _renderTarget.Render(drawingVisual);
            DrawingImage.Source = _renderTarget;
        }

        private void ClearFigureInputs()
        {
            TxtX.Text = "50";
            TxtY.Text = "50";
            TxtW.Text = "100";
            TxtH.Text = "80";
        }

        private void DrawSelectionBorder(DrawingContext dc, Figure figure)
        {
            Rect bounds = GetFigureBounds(figure);
            dc.DrawRectangle(null, _selectionPen, bounds);
        }

        private Rect GetFigureBounds(Figure figure)
        {
            if (figure is Rectangle rect)
            {
                return new Rect(rect.X, rect.Y, rect.Width, rect.Height);
            }
            else if (figure is Ellipse ellipse)
            {
                return new Rect(ellipse.X, ellipse.Y, ellipse.Width, ellipse.Height);
            }
            else if (figure is Polygon polygon)
            {
                double minX = double.MaxValue, minY = double.MaxValue;
                double maxX = double.MinValue, maxY = double.MinValue;

                foreach (var point in polygon.Points)
                {
                    if (point.X < minX) minX = point.X;
                    if (point.Y < minY) minY = point.Y;
                    if (point.X > maxX) maxX = point.X;
                    if (point.Y > maxY) maxY = point.Y;
                }

                return new Rect(minX, minY, maxX - minX, maxY - minY);
            }

            return new Rect(figure.X, figure.Y, figure.Width, figure.Height);
        }

        private bool IsPointInPolygon(Point point, Point[] polygon)
        {
            if (polygon == null || polygon.Length < 3)
                return false;

            bool inside = false;
            int j = polygon.Length - 1;

            for (int i = 0; i < polygon.Length; i++)
            {
                if (((polygon[i].Y > point.Y) != (polygon[j].Y > point.Y)) &&
                    (point.X < (polygon[j].X - polygon[i].X) * (point.Y - polygon[i].Y) /
                    (polygon[j].Y - polygon[i].Y) + polygon[i].X))
                {
                    inside = !inside;
                }
                j = i;
            }

            return inside;
        }
        /*
        private bool IsPointOnLineSegment(Point point, Point start, Point end, double tolerance = 2.0)
        {
            double distance = DistancePointToLineSegment(point, start, end);
            return distance <= tolerance;
        }
         
        private double DistancePointToLineSegment(Point point, Point start, Point end)
        {
            double dx = end.X - start.X;
            double dy = end.Y - start.Y;

            if (dx == 0 && dy == 0)
            {
                return Math.Sqrt(Math.Pow(point.X - start.X, 2) + Math.Pow(point.Y - start.Y, 2));
            }

            double t = ((point.X - start.X) * dx + (point.Y - start.Y) * dy) / (dx * dx + dy * dy);
            t = Math.Max(0, Math.Min(1, t));

            double nearestX = start.X + t * dx;
            double nearestY = start.Y + t * dy;

            return Math.Sqrt(Math.Pow(point.X - nearestX, 2) + Math.Pow(point.Y - nearestY, 2));
        }*/

        private bool IsPointInFigure(Point point, Figure figure)
        {
            if (figure is Rectangle rect)
            {
                return point.X >= rect.X - 2 && point.X <= rect.X + rect.Width + 2 &&
                       point.Y >= rect.Y - 2 && point.Y <= rect.Y + rect.Height + 2;
            }
            else if (figure is Ellipse ellipse)
            {
                double centerX = ellipse.X + ellipse.Width / 2.0;
                double centerY = ellipse.Y + ellipse.Height / 2.0;
                double radiusX = ellipse.Width / 2.0;
                double radiusY = ellipse.Height / 2.0;

                double tolerance = 3.0;
                double dx = point.X - centerX;
                double dy = point.Y - centerY;

                double value = (dx * dx) / (radiusX * radiusX) + (dy * dy) / (radiusY * radiusY);
                return value <= 1.0 + tolerance;
            }
            else if (figure is Truck truck)
            {
                return point.X >= truck.X - 2 && point.X <= truck.X + truck.Width + 2 &&
                       point.Y >= truck.Y - 2 && point.Y <= truck.Y + truck.Height + 2;
            }
            else if (figure is Polygon polygon)
            {
                if (polygon.Points == null || polygon.Points.Length < 3)
                    return false;

                Rect bounds = GetFigureBounds(figure);
                if (!bounds.Contains(point))
                    return false;

                return IsPointInPolygon(point, polygon.Points);
            }

            return false;
        }

        private void BtnDrawTruck_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int x = int.Parse(TxtX.Text);
                int y = int.Parse(TxtY.Text);
                int width = int.Parse(TxtW.Text);
                int height = int.Parse(TxtH.Text);

                if (width <= 0 || height <= 0)
                {
                    MessageBox.Show(
                        "Размеры грузовика должны быть больше нуля!",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (Init.DrawingImage != null)
                {
                    double canvasWidth = Init.DrawingImage.ActualWidth;
                    double canvasHeight = Init.DrawingImage.ActualHeight;

                    if (x < 0 || y < 0)
                    {
                        MessageBox.Show(
                            $"Координаты не могут быть отрицательными!\n" +
                            $"X: {x}, Y: {y}",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    if (x + width > canvasWidth)
                    {
                        MessageBox.Show(
                            $"Грузовик выходит за правую границу холста!\n" +
                            $"Позиция X: {x}, Ширина: {width}\n" +
                            $"Правый край: {x + width}, Граница холста: {canvasWidth}\n\n" +
                            $"Уменьшите ширину или измените координату X",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    if (y + height > canvasHeight)
                    {
                        MessageBox.Show(
                            $"Грузовик выходит за нижнюю границу холста!\n" +
                            $"Позиция Y: {y}, Высота: {height}\n" +
                            $"Нижний край: {y + height}, Граница холста: {canvasHeight}\n\n" +
                            $"Уменьшите высоту или измените координату Y",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }
                }

                Truck truck = new Truck(x, y, width, height);
                ShapeContainer.AddFigure(truck);
                Redraw();
                ClearFigureInputs();
                TxtStatus.Text = "Статус: Грузовик добавлен";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при создании грузовика: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void DrawingImage_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            DrawingImage.Cursor = Cursors.Arrow;
        }

        private void DrawingImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point clickPoint = e.GetPosition(DrawingImage);

            Figure clickedFigure = null;
            for (int i = ShapeContainer.FigureList.Count - 1; i >= 0; i--)
            {
                if (IsPointInFigure(clickPoint, ShapeContainer.FigureList[i]))
                {
                    clickedFigure = ShapeContainer.FigureList[i];
                    break;
                }
            }

            if (clickedFigure != null)
            {
                _selectedFigure = clickedFigure;
                _isDragging = true;
                _startDragPoint = clickPoint;

                TxtStatus.Text = $"Статус: Выбрана фигура ({_selectedFigure.GetType().Name})";
                DrawingImage.Cursor = Cursors.SizeAll;
                Redraw();
            }
            else
            {
                _selectedFigure = null;
                _isDragging = false;
                TxtStatus.Text = "Статус: Нет выбранной фигуры";
                DrawingImage.Cursor = Cursors.Arrow;
                Redraw();
            }
        }

        private void BtnMove_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ShapeContainer.FigureList.Count > 0)
                {
                    Figure lastFigure = ShapeContainer.FigureList[ShapeContainer.FigureList.Count - 1];
                    lastFigure.MoveTo(10, 10);
                    Redraw();
                }
                else
                {
                    MessageBox.Show("Нет фигур для перемещения");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void DrawingImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && _selectedFigure != null)
            {
                Point currentPoint = e.GetPosition(DrawingImage);

                int deltaX = (int)(currentPoint.X - _startDragPoint.X);
                int deltaY = (int)(currentPoint.Y - _startDragPoint.Y);

                if (deltaX != 0 || deltaY != 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Попытка перемещения на {deltaX},{deltaY}");

                    if (CanMoveFigure(_selectedFigure, deltaX, deltaY))
                    {
                        _selectedFigure.MoveTo(deltaX, deltaY);
                        _startDragPoint = currentPoint;
                        Redraw();
                        System.Diagnostics.Debug.WriteLine("Фигура перемещена");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Перемещение ЗАПРЕЩЕНО - выход за границы!");
                    }
                }
            }
            else
            {
                Point currentPoint = e.GetPosition(DrawingImage);
                bool isOverFigure = false;

                for (int i = ShapeContainer.FigureList.Count - 1; i >= 0; i--)
                {
                    if (IsPointInFigure(currentPoint, ShapeContainer.FigureList[i]))
                    {
                        isOverFigure = true;
                        break;
                    }
                }

                DrawingImage.Cursor = isOverFigure ? Cursors.Hand : Cursors.Arrow;
            }
        }

        private void DrawingImage_MouseLeave(object sender, MouseEventArgs e)
        {
            _isDragging = false;
            DrawingImage.Cursor = Cursors.Arrow;
        }
        private void BtnAddFigure_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int x = int.Parse(TxtX.Text);
                int y = int.Parse(TxtY.Text);
                int w = int.Parse(TxtW.Text);
                int h = int.Parse(TxtH.Text);

                if (w <= 0 || h <= 0)
                {
                    MessageBox.Show(
                        "Размеры фигуры должны быть больше нуля!",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (Init.DrawingImage != null)
                {
                    double canvasWidth = Init.DrawingImage.ActualWidth;
                    double canvasHeight = Init.DrawingImage.ActualHeight;

                    if (x < 0 || y < 0)
                    {
                        MessageBox.Show(
                            $"Координаты не могут быть отрицательными!\n" +
                            $"X: {x}, Y: {y}",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    if (x + w > canvasWidth)
                    {
                        MessageBox.Show(
                            $"Фигура выходит за правую границу холста!\n" +
                            $"Позиция X: {x}, Ширина: {w}\n" +
                            $"Правый край: {x + w}, Граница холста: {canvasWidth}",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    if (y + h > canvasHeight)
                    {
                        MessageBox.Show(
                            $"Фигура выходит за нижнюю границу холста!\n" +
                            $"Позиция Y: {y}, Высота: {h}\n" +
                            $"Нижний край: {y + h}, Граница холста: {canvasHeight}",
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }
                }

                string type = ((ComboBoxItem)CmbFigureType.SelectedItem).Content.ToString();
                Figure figure = null;

                switch (type)
                {
                    case "Прямоугольник":
                        figure = new Rectangle(x, y, w, h);
                        break;
                    case "Квадрат":
                        figure = new Square(x, y, w);
                        break;
                    case "Эллипс":
                        figure = new Ellipse(x, y, w, h);
                        break;
                    case "Окружность":
                        figure = new Circle(x, y, w);
                        break;
                    case "Треугольник":
                        if (Init.DrawingImage != null)
                        {
                            double canvasWidth = Init.DrawingImage.ActualWidth;
                            double canvasHeight = Init.DrawingImage.ActualHeight;

                            if (x < 0 || y < 0)
                            {
                                MessageBox.Show(
                                    $"Координаты треугольника не могут быть отрицательными!\n" +
                                    $"X: {x}, Y: {y}",
                                    "Ошибка",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                                return;
                            }

                            if (x + w > canvasWidth)
                            {
                                MessageBox.Show(
                                    $"Треугольник выходит за правую границу холста!\n" +
                                    $"Позиция X: {x}, Ширина: {w}\n" +
                                    $"Правый край: {x + w}, Граница холста: {canvasWidth}",
                                    "Ошибка",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                                return;
                            }

                            if (y + h > canvasHeight)
                            {
                                MessageBox.Show(
                                    $"Треугольник выходит за нижнюю границу холста!\n" +
                                    $"Позиция Y: {y}, Высота: {h}\n" +
                                    $"Нижний край: {y + h}, Граница холста: {canvasHeight}",
                                    "Ошибка",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                                return;
                            }
                        }

                        figure = new Triangle(x, y, w, h);
                        break;
                }

                if (figure != null)
                {
                    ShapeContainer.AddFigure(figure);
                    Redraw();
                    ClearFigureInputs();
                    TxtStatus.Text = $"Статус: Добавлена фигура ({type})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка ввода данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanMoveFigure(Figure figure, int deltaX, int deltaY)
        {
            if (figure == null || Init.DrawingImage == null)
                return false;

            double canvasWidth = _canvasWidth;
            double canvasHeight = _canvasHeight;

            if (figure is Rectangle rect)
            {
                int newX = rect.X + deltaX;
                int newY = rect.Y + deltaY;
                return (newX >= 0) && (newY >= 0) &&
                       (newX + rect.Width <= canvasWidth) &&
                       (newY + rect.Height <= canvasHeight);
            }
            else if (figure is Ellipse ellipse)
            {
                int newX = ellipse.X + deltaX;
                int newY = ellipse.Y + deltaY;
                return (newX >= 0) && (newY >= 0) &&
                       (newX + ellipse.Width <= canvasWidth) &&
                       (newY + ellipse.Height <= canvasHeight);
            }
            else if (figure is Truck truck)
            {
                int newX = truck.X + deltaX;
                int newY = truck.Y + deltaY;
                return (newX >= 0) && (newY >= 0) &&
                       (newX + truck.Width <= canvasWidth) &&
                       (newY + truck.Height <= canvasHeight);
            }
            else if (figure is Polygon polygon)
            {
                if (polygon.Points == null || polygon.Points.Length == 0)
                    return false;
                foreach (var point in polygon.Points)
                {
                    double newX = point.X + deltaX;
                    double newY = point.Y + deltaY;
                    if (newX < 0 || newX > canvasWidth || newY < 0 || newY > canvasHeight)
                        return false;
                }
                return true;
            }

            return false;
        }

        private void BtnDeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFigure != null)
            {
                ShapeContainer.RemoveFigure(_selectedFigure);
                _selectedFigure = null;
                TxtStatus.Text = "Статус: Фигура удалена";
                Redraw();
            }
            else
            {
                MessageBox.Show("Сначала выберите фигуру для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ShapeContainer.FigureList.Clear();
            Redraw();
            ShapeContainer.FigureList.Clear();
            _selectedFigure = null;
            TxtStatus.Text = "Статус: Все фигуры удалены";
            ClearFigureInputs();
            TxtPointCount.Text = "3";
            TxtPointX.Text = "0";
            TxtPointY.Text = "0";
            Redraw();
        }

        private void BtnAddPoint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int pointCount = int.Parse(TxtPointCount.Text);
                int coordX = int.Parse(TxtPointX.Text);
                int coordY = int.Parse(TxtPointY.Text);

                if (_currentPoint == 0)
                {
                    _currentPolygon = new Polygon(pointCount);
                    TxtPointCount.IsEnabled = false;
                }

                if (_currentPolygon != null && _currentPoint < _currentPolygon.Points.Length)
                {
                    _currentPolygon.Points[_currentPoint] = new Point(coordX, coordY);
                    _currentPoint++;

                    if (_currentPoint == _currentPolygon.Points.Length)
                    {
                        BtnDrawPolygon.IsEnabled = true;
                        BtnAddPoint.IsEnabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления точки: {ex.Message}");
            }
            TxtPointX.Text = "0";
            TxtPointY.Text = "0";
            TxtPointX.Focus();
        }

        private void BtnDrawPolygon_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPolygon != null)
            {
                if (Init.DrawingImage != null)
                {
                    foreach (var point in _currentPolygon.Points)
                    {
                        if (point.X < 0 || point.Y < 0 ||
                            point.X > Init.DrawingImage.ActualWidth ||
                            point.Y > Init.DrawingImage.ActualHeight)
                        {
                            MessageBox.Show(
                                "Многоугольник выходит за границы холста!",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }
                }

                ShapeContainer.AddFigure(_currentPolygon);
                Redraw();

                _currentPolygon = null;
                _currentPoint = 0;
                TxtPointCount.IsEnabled = true;
                BtnDrawPolygon.IsEnabled = false;
                BtnAddPoint.IsEnabled = true;
                TxtPointCount.Text = "3";
                TxtPointX.Text = "0";
                TxtPointY.Text = "0";
                TxtStatus.Text = "Статус: Многоугольник добавлен";
            }
        }
    }
}