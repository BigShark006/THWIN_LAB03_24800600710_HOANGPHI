using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace bai02_themsuaqlysinhvien
{
    public partial class FormDanhSachSinhVien : Form
    {
        private readonly List<SinhVien> _danhSachSV = new List<SinhVien>();

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
            CauHinhDataGridView();
            KhoiTaoDuLieuMau();
            CapNhatLenBang();
        }

        private void CauHinhDataGridView()
        {
            dgvDanhSach.AllowUserToAddRows = false;
            dgvDanhSach.ReadOnly = true;
            dgvDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSach.MultiSelect = false;
            dgvDanhSach.RowHeadersVisible = false;
            dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Tự tạo 6 cột nếu trên Designer chưa thêm cột thủ công
            if (dgvDanhSach.Columns.Count == 0)
            {
                dgvDanhSach.Columns.Add("colMaSV", "Mã SV");
                dgvDanhSach.Columns.Add("colHoTen", "Họ và Tên");
                dgvDanhSach.Columns.Add("colNgaySinh", "Ngày sinh");
                dgvDanhSach.Columns.Add("colGioiTinh", "Giới tính");
                dgvDanhSach.Columns.Add("colKhoa", "Khoa");
                dgvDanhSach.Columns.Add("colDiemTB", "Điểm TB");
            }

            dgvDanhSach.CellFormatting += dgvDanhSach_CellFormatting;
        }

        private void KhoiTaoDuLieuMau()
        {
            _danhSachSV.Add(new SinhVien("SV001", "Nguyễn Văn An", new DateTime(2003, 5, 12), "Nam", "Công nghệ thông tin", 8.2));
            _danhSachSV.Add(new SinhVien("SV002", "Trần Thị Bích", new DateTime(2003, 8, 20), "Nữ", "Quản trị kinh doanh", 7.5));
            _danhSachSV.Add(new SinhVien("SV003", "Lê Văn Cường", new DateTime(2004, 1, 15), "Nam", "Kỹ thuật Công trình", null));
        }

        private void CapNhatLenBang()
        {
            dgvDanhSach.Rows.Clear();
            foreach (var sv in _danhSachSV)
            {
                dgvDanhSach.Rows.Add(
                    sv.MaSV,
                    sv.HoTen,
                    sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.GioiTinh,
                    sv.Khoa,
                    sv.DiemTB
                );
            }

            // Tự động cập nhật Label tổng số sinh viên nếu có trên Form
            var lblTong = this.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Name == "lblTongSo" || l.Text.StartsWith("Tổng số sinh viên"));
            if (lblTong != null)
            {
                lblTong.Text = $"Tổng số sinh viên: {_danhSachSV.Count}";
            }
        }

        // Hiển thị "Chưa có" khi Điểm TB là null
        private void dgvDanhSach_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }

        // Nút THÊM MỚI
        private void btnThem_Click(object sender, EventArgs e)
        {
            List<string> dsMaHienCo = _danhSachSV.Select(sv => sv.MaSV).ToList();

            using (FormChiTietSinhVien frm = new FormChiTietSinhVien(dsMaHienCo))
            {
                if (frm.ShowDialog() == DialogResult.OK && frm.SinhVienKetQua != null)
                {
                    _danhSachSV.Add(frm.SinhVienKetQua);
                    CapNhatLenBang();
                }
            }
        }

        // Nút SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvDanhSach.CurrentRow.Index;
            SinhVien svDangChon = _danhSachSV[index];

            using (FormChiTietSinhVien frm = new FormChiTietSinhVien(svDangChon))
            {
                if (frm.ShowDialog() == DialogResult.OK && frm.SinhVienKetQua != null)
                {
                    _danhSachSV[index] = frm.SinhVienKetQua;
                    CapNhatLenBang();
                }
            }
        }

        // Nút XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvDanhSach.CurrentRow.Index;
            SinhVien svCanXoa = _danhSachSV[index];

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên '{svCanXoa.HoTen}' ({svCanXoa.MaSV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                _danhSachSV.RemoveAt(index);
                CapNhatLenBang();
            }
        }
    }
}