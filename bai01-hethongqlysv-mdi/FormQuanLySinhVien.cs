using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bai01_hethongqlysv_mdi
{
    public partial class FormQuanLySinhVien : Form
    {
        public FormQuanLySinhVien()
        {
            InitializeComponent();
        }

        private void ThemDuLieuMau()
        {
            // Tắt dòng trống mặc định ở cuối DataGridView và chọn sẵn giới tính Nam
            dgvKetQua.AllowUserToAddRows = false;
            rdoNam.Checked = true;
            lbNganh.SelectedIndex = 0;

            // Thêm 3 sinh viên mẫu đúng thứ tự cột: Mã SV, Họ tên, Ngày sinh, Giới tính, Khoa, Điểm TB
            dgvKetQua.Rows.Add("2480060001", "Nguyễn Văn An", "15/05/2006", "Nam", "Công nghệ thông tin", "8.5");
            dgvKetQua.Rows.Add("2480060002", "Trần Thị Bích Ngọc", "22/09/2006", "Nữ", "Quản trị kinh doanh", "7.8");
            dgvKetQua.Rows.Add("2480060003", "Lê Hoàng Minh", "08/12/2005", "Nam", "Kỹ thuật Công trình", "9.1");

            // Cập nhật label tổng số sinh viên
            txtTong.Text = dgvKetQua.Rows.Count.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {

        }
    }
}
