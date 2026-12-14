using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace bai02_themsuaqlysinhvien
{
    public partial class FormChiTietSinhVien : Form
    {
        private readonly List<string> _danhSachMaSVHienCo = new List<string>();
        private readonly bool _laCheDoSua = false;

        // Property trả dữ liệu sinh viên về cho FormDanhSachSinhVien
        public SinhVien? SinhVienKetQua { get; private set; }

        public FormChiTietSinhVien()
        {
            InitializeComponent();
        }

        // Constructor 1: Mở ở chế độ THÊM MỚI
        public FormChiTietSinhVien(List<string> danhSachMaSVHienCo) : this()
        {
            this.Text = "Thêm sinh viên mới";
            _danhSachMaSVHienCo = danhSachMaSVHienCo ?? new List<string>();
            _laCheDoSua = false;

            txtMaSV.Enabled = true;
            rdoNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
        }

        // Constructor 2: Mở ở chế độ SỬA
        public FormChiTietSinhVien(SinhVien svCanSua) : this()
        {
            this.Text = "Sửa thông tin sinh viên";
            _laCheDoSua = true;

            txtMaSV.Text = svCanSua.MaSV;
            txtMaSV.Enabled = false;
            txtHoTen.Text = svCanSua.HoTen;
            dtpNgaySinh.Value = svCanSua.NgaySinh;

            if (svCanSua.GioiTinh == "Nữ")
                rdoNu.Checked = true;
            else
                rdoNam.Checked = true;

            cboKhoa.Text = svCanSua.Khoa;
            txtDiemTB.Text = svCanSua.DiemTB.HasValue ? svCanSua.DiemTB.Value.ToString() : "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string khoa = cboKhoa.Text.Trim();
            string gioiTinh = rdoNu.Checked ? "Nữ" : "Nam";

            if (string.IsNullOrEmpty(maSV) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show(
                    "Mã SV và Họ tên không được để trống!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                if (string.IsNullOrEmpty(maSV)) txtMaSV.Focus();
                else txtHoTen.Focus();
                return;
            }

            if (!_laCheDoSua && _danhSachMaSVHienCo.Any(m => m.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    $"Mã sinh viên '{maSV}' đã tồn tại trong danh sách!",
                    "Trùng mã sinh viên",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            double? diemTB = null;
            string chuoiDiem = txtDiemTB.Text.Trim();
            if (!string.IsNullOrEmpty(chuoiDiem))
            {
                if (!double.TryParse(chuoiDiem, out double diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show(
                        "Điểm TB phải là số hợp lệ trong khoảng từ 0 đến 10!",
                        "Sai định dạng điểm",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return;
                }
                diemTB = diem;
            }

            SinhVienKetQua = new SinhVien(
                maSV,
                hoTen,
                dtpNgaySinh.Value.Date,
                gioiTinh,
                khoa,
                diemTB
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}