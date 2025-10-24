using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bai02
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }

    public class PaintCanvas : Canvas
    {
        private Random random = new Random();

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            double x = random.NextDouble() * (this.ActualWidth - 100);
            double y = random.NextDouble() * (this.ActualHeight - 100);

            dc.DrawText(
                new FormattedText(
                    "Paint Event",
                    System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Arial"),
                    48,
                    Brushes.Black,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip),
                new Point(x, y));
        }
    }
}