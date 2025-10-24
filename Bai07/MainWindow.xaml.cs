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

namespace Bai07
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int _tongTien = 0;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < 15; i++)
            {
                Button seatButton = new Button
                {
                    Content = $"{i + 1}",
                    Margin = new Thickness(3),
                    FontSize = 14,
                    Tag = "Available",
                    Background = Brushes.White,
                    FontWeight = FontWeights.Bold
                };
                seatButton.Click += seatButton_Click;
                seatGrid.Children.Add(seatButton);
            }
        }

        private void seatButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string currentState = (string)button.Tag;

            double seatRow = (int.Parse(button.Content.ToString()) - 1) / 5;

            switch (currentState)
            {
                case "Available":
                    button.Background = Brushes.Blue;
                    button.Tag = "Selecting";
                    switch (seatRow)
                    {
                        case 0:
                            _tongTien += 5000;
                            break;

                        case 1:
                            _tongTien += 6500;
                            break;

                        case 2:
                            _tongTien += 8000;
                            break;
                    }
                    break;

                case "Selecting":
                    button.Background = Brushes.White;
                    button.Tag = "Available";
                    switch (seatRow)
                    {
                        case 0:
                            _tongTien -= 5000;
                            break;

                        case 1:
                            _tongTien -= 6500;
                            break;

                        case 2:
                            _tongTien -= 8000;
                            break;
                    }
                    break;

                case "Sold":
                    MessageBox.Show("Vị trí này đã được bán vé!", "Đã bán");
                    break;
            }
            txtThanhTien.Text = _tongTien + " VNĐ";
        }

        private void btnHuyBo_Click(object sender, RoutedEventArgs e)
        {
            foreach (Button button in seatGrid.Children)
            {
                if ((string)button.Tag == "Selecting")
                {
                    button.Background = Brushes.White;
                    button.Tag = "Available";
                }
            }
            _tongTien = 0;
            txtThanhTien.Text = _tongTien.ToString() + " VNĐ";
        }

        private void btnChon_Click(object sender, RoutedEventArgs e)
        {
            foreach (Button button in seatGrid.Children)
            {
                if ((string)button.Tag == "Selecting")
                {
                    button.Background = Brushes.Yellow;
                    button.Tag = "Sold";
                }
            }
            _tongTien = 0;
        }

        private void btnKetThuc_Click(object sender, RoutedEventArgs e)
        {
            _tongTien = 0;
            txtThanhTien.Text = _tongTien.ToString() + " VNĐ";
            foreach (Button button in seatGrid.Children)
            {
                button.Background = Brushes.White;
                button.Tag = "Available";
            }
        }
    }
}