using System;
using System.Windows.Forms;

namespace bai01_hethongqlysv_mdi
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
            // Ẩn dòng trống có dấu * mặc định ở cuối bảng
            dgvKhoaHoc.AllowUserToAddRows = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maKH = txtMakhoa.Text.Trim();
            string tenKH = txtTenkhoa.Text.Trim();
            int soTinChi = (int)nudSotinchi.Value;

            // 1. Kiểm tra dữ liệu rỗng
            if (string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(tenKH))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Mã khóa học và Tên khóa học!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMakhoa.Focus();
                return;
            }

            if (soTinChi <= 0)
            {
                MessageBox.Show(
                    "Số tín chỉ phải lớn hơn 0!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                nudSotinchi.Focus();
                return;
            }

            // 2. Kiểm tra trùng Mã khóa học trong DataGridView
            foreach (DataGridViewRow row in dgvKhoaHoc.Rows)
            {
                if (row.Cells["colMakhoa"].Value?.ToString() == maKH)
                {
                    MessageBox.Show(
                        "Mã khóa học này đã tồn tại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMakhoa.Focus();
                    return;
                }
            }

            // 3. Thêm dòng mới vào DataGridView (đúng thứ tự: colMakhoa, colTenkhoa, colSotinchi)
            dgvKhoaHoc.Rows.Add(maKH, tenKH, soTinChi);

            // 4. Xóa trắng ô nhập để nhập tiếp
            txtMakhoa.Clear();
            txtTenkhoa.Clear();
            nudSotinchi.Value = 0;
            txtMakhoa.Focus();
        }
    }
}