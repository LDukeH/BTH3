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

namespace Bai06
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double _lastNumber = 0;
        private bool _isNewEntry = true;
        private string _operation = "";
        private double _memoryValue = 0;

        public MainWindow()
        {
            InitializeComponent();
            txtDisplay.Text = "0";
        }

        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Content.ToString();

            if (_isNewEntry)
            {
                txtDisplay.Text = "";
                _isNewEntry = false;
            }

            if (txtDisplay.Text == "0" && number != ".")
            {
                txtDisplay.Text = number;
                return;
            }

            if (number == "." && txtDisplay.Text.Contains(".")) return;
            txtDisplay.Text += number;
        }

        private void CEButton_Click(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "0";
            _lastNumber = 0;
        }

        private void CButton_Click(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void BackSpaceButton_Click(object sender, RoutedEventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
            }
        }

        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string operation = button.Content.ToString();

            double.TryParse(txtDisplay.Text, out double currNumber);

            switch (operation)
            {
                case "+":
                case "-":
                case "*":
                case "/":
                    _lastNumber = currNumber;
                    _operation = operation;
                    _isNewEntry = true;
                    txtDisplay.Text += " " + operation;
                    break;

                case "+/-":
                    txtDisplay.Text = (currNumber * -1).ToString();
                    break;
            }
        }

        private void EqualsButton_Click(object sender, RoutedEventArgs e)
        {
            double.TryParse(txtDisplay.Text, out double currNumber);
            double result = 0;

            switch (_operation)
            {
                case "+":
                    result = _lastNumber + currNumber;
                    break;

                case "-":
                    result = _lastNumber - currNumber;
                    break;

                case "*":
                    result = _lastNumber * currNumber;
                    break;

                case "/":
                    if (currNumber == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        _isNewEntry = true;
                        _operation = "";
                        txtDisplay.Text = "0";
                        return;
                    }
                    result = _lastNumber / currNumber;
                    break;
            }

            txtDisplay.Text = result.ToString();
            _isNewEntry = true;
            _operation = "";
        }

        private void SpecialOperation_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string content = button.Content.ToString();

            if (!double.TryParse(txtDisplay.Text, out double currentNumber))
            {
                return;
            }

            double result = 0;

            switch (content)
            {
                case "sqrt":
                    if (currentNumber < 0)
                    {
                        MessageBox.Show("Invalid input for square root.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    result = Math.Sqrt(currentNumber);
                    txtDisplay.Text = result.ToString();
                    _isNewEntry = true;
                    break;

                case "1/x":
                    if (currentNumber == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    result = 1.0 / currentNumber;
                    txtDisplay.Text = result.ToString();
                    _isNewEntry = true;
                    break;

                case "%":
                    if (_operation == "+" || _operation == "-")
                    {
                        result = _lastNumber * (currentNumber / 100);
                    }
                    else if (_operation == "*" || _operation == "/")
                    {
                        result = (currentNumber / 100);
                    }
                    else
                    {
                        result = 0;
                    }
                    txtDisplay.Text = result.ToString();
                    break;
            }
        }

        private void MemoryButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string content = button.Content.ToString();

            double.TryParse(txtDisplay.Text, out double currNumber);

            switch (content)
            {
                case "MS":
                    _memoryValue = currNumber;
                    break;

                case "MR":
                    txtDisplay.Text = _memoryValue.ToString();
                    break;

                case "M+":
                    _memoryValue += currNumber;
                    break;

                case "MC":
                    _memoryValue = 0;
                    break;
            }
        }
    }
}