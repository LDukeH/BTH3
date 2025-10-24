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
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Bai08
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public class TaiKhoan : INotifyPropertyChanged
    {
        //để bắt sự kiện thay đổi
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _soTaiKhoan;

        public string SoTaiKhoan
        {
            get { return _soTaiKhoan; }
            set
            {
                if (_soTaiKhoan != value)
                {
                    _soTaiKhoan = value;
                    OnPropertyChanged("SoTaiKhoan");
                }
            }
        }

        private string _tenKhachHang;

        public string TenKhachHang
        {
            get { return _tenKhachHang; }
            set
            {
                if (_tenKhachHang != value)
                {
                    _tenKhachHang = value;
                    OnPropertyChanged("TenKhachHang");
                }
            }
        }

        private string _diaChi;

        public string DiaChi
        {
            get { return _diaChi; }
            set
            {
                if (_diaChi != value)
                {
                    _diaChi = value;
                    OnPropertyChanged("DiaChi");
                }
            }
        }

        private string _soTien;

        public string SoTien
        {
            get { return _soTien; }
            set
            {
                if (_soTien != value)
                {
                    _soTien = value;
                    OnPropertyChanged("SoTien");
                }
            }
        }

        private int _stt;

        public int STT
        {
            get { return _stt; }
            set
            {
                if (_stt != value)
                {
                    _stt = value;
                    OnPropertyChanged("STT");
                }
            }
        }
    }

    public partial class MainWindow : Window
    {
        private ObservableCollection<TaiKhoan> _danhSachTaiKhoan = new ObservableCollection<TaiKhoan>();

        public MainWindow()
        {
            InitializeComponent();
            dataGridTaiKhoan.ItemsSource = _danhSachTaiKhoan;
            _danhSachTaiKhoan.CollectionChanged += DanhSachTaiKhoan_CollectionChanged;
        }

        private void DanhSachTaiKhoan_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            for (int i = 0; i < _danhSachTaiKhoan.Count; i++)
            {
                _danhSachTaiKhoan[i].STT = i + 1;
            }
        }

        private void themBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSTK.Text) ||
               string.IsNullOrWhiteSpace(txtTenKH.Text) ||
               string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
               string.IsNullOrWhiteSpace(txtSoTien.Text)
              )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ và đúng định dạng thông tin tài khoản.");
                return;
            }

            foreach (TaiKhoan tk in _danhSachTaiKhoan)
            {
                if (tk.SoTaiKhoan == txtSTK.Text)
                {
                    tk.TenKhachHang = txtTenKH.Text;
                    tk.DiaChi = txtDiaChi.Text;
                    tk.SoTien = txtSoTien.Text;
                    return;
                }
            }

            TaiKhoan taiKhoan = new TaiKhoan
            {
                SoTaiKhoan = txtSTK.Text,
                TenKhachHang = txtTenKH.Text,
                DiaChi = txtDiaChi.Text,
                SoTien = txtSoTien.Text
            };

            _danhSachTaiKhoan.Add(taiKhoan);
        }

        private void dataGridTaiKhoan_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            TaiKhoan selectedItem = (TaiKhoan)dataGridTaiKhoan.SelectedItem;
            if (selectedItem != null)
            {
                txtSTK.Text = selectedItem.SoTaiKhoan;
                txtTenKH.Text = selectedItem.TenKhachHang;
                txtDiaChi.Text = selectedItem.DiaChi;
                txtSoTien.Text = selectedItem.SoTien;
            }
        }

        private void xoaBtn_Click(object sender, RoutedEventArgs e)
        {
            if (txtSTK.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa.");
                return;
            }
            TaiKhoan? taiKhoanToRemove = null;
            foreach (var taiKhoan in _danhSachTaiKhoan)
            {
                if (taiKhoan.SoTaiKhoan == txtSTK.Text)
                {
                    taiKhoanToRemove = taiKhoan;
                    break;
                }
            }

            _danhSachTaiKhoan.Remove(taiKhoanToRemove!);
        }

        private void thoatBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}