using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace Bai09
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public class SinhVien : INotifyPropertyChanged
    {
        //để bắt sự kiện thay đổi
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _MSV;

        public string MSV
        {
            get { return _MSV; }
            set
            {
                if (_MSV != value)
                {
                    _MSV = value;
                    OnPropertyChanged("MSV");
                }
            }
        }

        private string _hoTen;

        public string hoTen
        {
            get { return _hoTen; }
            set
            {
                if (_hoTen != value)
                {
                    _hoTen = value;
                    OnPropertyChanged("hoTen");
                }
            }
        }

        private string _nganh;

        public string Nganh
        {
            get { return _nganh; }
            set
            {
                if (_nganh != value)
                {
                    _nganh = value;
                    OnPropertyChanged("Nganh");
                }
            }
        }

        private string _gioiTinh;

        public string gioiTinh
        {
            get { return _gioiTinh; }
            set
            {
                if (_gioiTinh != value)
                {
                    _gioiTinh = value;
                    OnPropertyChanged("gioiTinh");
                }
            }
        }

        private int _soMon;

        public int soMon
        {
            get { return _soMon; }
            set
            {
                if (_soMon != value)
                {
                    _soMon = value;
                    OnPropertyChanged("soMon");
                }
            }
        }
    }

    public partial class MainWindow : Window
    {
        private ObservableCollection<SinhVien> _danhSachSinhVien = new ObservableCollection<SinhVien>();

        public MainWindow()
        {
            InitializeComponent();
            dataGridSinhVien.ItemsSource = _danhSachSinhVien;
        }

        private void clear()
        {
            txtHoTen.Clear();
            txtMSV.Clear();

            gtNam.IsChecked = true;
            monHocDaChon.Items.Clear();
            monHocDangChon.Items.Clear();
            monHocDangChon.Items.Add("Toán cao cấp");
            monHocDangChon.Items.Add("Lập trình hướng đối tượng");
            monHocDangChon.Items.Add("Cơ sở dữ liệu");
            monHocDangChon.Items.Add("Mạng máy tính");
            monHocDangChon.Items.Add("Hệ điều hành");
        }

        private void themBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
               string.IsNullOrWhiteSpace(txtMSV.Text) ||
               string.IsNullOrWhiteSpace(txtNganh.Text) || monHocDaChon.Items.Count == 0
              )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ và đúng định dạng thông tin tài khoản.");
                return;
            }

            string gioiTinh = (bool)gtNam.IsChecked ? "Nam" : "Nữ";

            SinhVien sinhVien = new SinhVien
            {
                MSV = txtMSV.Text,
                hoTen = txtHoTen.Text,
                Nganh = txtNganh.Text,
                gioiTinh = gioiTinh,
                soMon = monHocDaChon.Items.Count
            };
            _danhSachSinhVien.Add(sinhVien);
            clear();
        }

        private void themMonBtn_Click(object sender, RoutedEventArgs e)
        {
            var selected = new List<object>(monHocDangChon.SelectedItems.Cast<object>());
            foreach (var item in selected)
            {
                monHocDangChon.Items.Remove(item);
                monHocDaChon.Items.Add(item);
            }
        }

        private void xoaMonBtn_Click(object sender, RoutedEventArgs e)
        {
            var selected = new List<object>(monHocDaChon.SelectedItems.Cast<object>());
            foreach (var item in selected)
            {
                monHocDaChon.Items.Remove(item);
                monHocDangChon.Items.Add(item);
            }
        }

        private void xoaBtn_Click(object sender, RoutedEventArgs e)
        {
            SinhVien sinhVien = (SinhVien)dataGridSinhVien.SelectedItem;
            if (sinhVien != null)
            {
                _danhSachSinhVien.Remove(sinhVien);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.");
            }
        }
    }
}