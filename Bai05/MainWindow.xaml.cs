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

namespace Bai05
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

        private void cong_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNumber1.Text) || string.IsNullOrEmpty(txtNumber2.Text)) return;
            decimal a = decimal.Parse(txtNumber1.Text);
            decimal b = decimal.Parse(txtNumber2.Text);

            txtAnswer.Text = (a + b).ToString();
        }

        private void tru_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNumber1.Text) || string.IsNullOrEmpty(txtNumber2.Text)) return;
            decimal a = decimal.Parse(txtNumber1.Text);
            decimal b = decimal.Parse(txtNumber2.Text);

            txtAnswer.Text = (a - b).ToString();
        }

        private void nhan_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNumber1.Text) || string.IsNullOrEmpty(txtNumber2.Text)) return;
            decimal a = decimal.Parse(txtNumber1.Text);
            decimal b = decimal.Parse(txtNumber2.Text);

            txtAnswer.Text = (a * b).ToString();
        }

        private void chia_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNumber1.Text) || string.IsNullOrEmpty(txtNumber2.Text)) return;
            decimal a = decimal.Parse(txtNumber1.Text);
            decimal b = decimal.Parse(txtNumber2.Text);
            if (b == 0)
                txtAnswer.Text = "Cannot divide by zero!";
            else
                txtAnswer.Text = (a / b).ToString();
        }
    }
}