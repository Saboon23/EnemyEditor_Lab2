using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EnemyEditor
{
    public class CIcon
    {
        public string fileName;
        public Rectangle rect;

        public CIcon(string path)
        {
            fileName = System.IO.Path.GetFileName(path);
            rect = new Rectangle();
            rect.Width = 50;
            rect.Height = 50;
            rect.Margin = new System.Windows.Thickness(5);

            ImageBrush ib = new ImageBrush();
            ib.ImageSource = new BitmapImage(new Uri(path, UriKind.Absolute));
            rect.Fill = ib;
            rect.Stroke = Brushes.Black;
            rect.StrokeThickness = 1;
        }
    }
}