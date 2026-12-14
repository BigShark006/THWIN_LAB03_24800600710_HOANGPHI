namespace bai01_hethongqlysv_mdi
{
    partial class FormQuanLySinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lbNganh = new ComboBox();
            txtDiem = new TextBox();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            label6 = new Label();
            label5 = new Label();
            dtpNgaySinh = new DateTimePicker();
            label7 = new Label();
            label4 = new Label();
            txtHoTen = new TextBox();
            label3 = new Label();
            txtMaSV = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnThem = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            label8 = new Label();
            txtTimKiem = new TextBox();
            dgvKetQua = new DataGridView();
            colMSSV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colNganh = new DataGridViewTextBoxColumn();
            colDiem = new DataGridViewTextBoxColumn();
            label9 = new Label();
            txtTong = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lbNganh);
            panel1.Controls.Add(txtDiem);
            panel1.Controls.Add(rdoNu);
            panel1.Controls.Add(rdoNam);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dtpNgaySinh);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtHoTen);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtMaSV);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 39);
            panel1.Name = "panel1";
            panel1.Size = new Size(681, 166);
            panel1.TabIndex = 1;
            // 
            // lbNganh
            // 
            lbNganh.DropDownStyle = ComboBoxStyle.DropDownList;
            lbNganh.Items.AddRange(new object[] { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình" });
            lbNganh.Location = new Point(87, 119);
            lbNganh.Name = "lbNganh";
            lbNganh.Size = new Size(240, 23);
            lbNganh.TabIndex = 8;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(536, 71);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(64, 23);
            txtDiem.TabIndex = 7;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(413, 73);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 6;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(313, 72);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 6;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(475, 75);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 5;
            label6.Text = "Điểm TB:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(234, 74);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 5;
            label5.Text = "Giới tính:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(87, 69);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(111, 23);
            dtpNgaySinh.TabIndex = 4;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 126);
            label7.Name = "label7";
            label7.Size = new Size(37, 15);
            label7.TabIndex = 3;
            label7.Text = "Khoa:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 75);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 3;
            label4.Text = "Ngày sinh:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(324, 29);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(234, 23);
            txtHoTen.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(257, 32);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 1;
            label3.Text = "Họ và tên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(67, 26);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(141, 23);
            txtMaSV.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 29);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "Mã SV:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(109, 15);
            label1.TabIndex = 0;
            label1.Text = "Thông tin sinh viên";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(18, 215);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(96, 36);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.DodgerBlue;
            btnCapNhat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(120, 215);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(96, 36);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.IndianRed;
            btnXoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(222, 215);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(96, 36);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.Gray;
            btnLamMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(324, 215);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(96, 36);
            btnLamMoi.TabIndex = 2;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 311);
            label8.Name = "label8";
            label8.Size = new Size(60, 15);
            label8.TabIndex = 3;
            label8.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(93, 261);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(300, 23);
            txtTimKiem.TabIndex = 4;
            // 
            // dgvKetQua
            // 
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.BackgroundColor = Color.White;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Columns.AddRange(new DataGridViewColumn[] { colMSSV, colHoTen, colNgaySinh, colGioiTinh, colNganh, colDiem });
            dgvKetQua.Location = new Point(18, 292);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.RowHeadersVisible = false;
            dgvKetQua.Size = new Size(658, 235);
            dgvKetQua.TabIndex = 5;
            // 
            // colMSSV
            // 
            colMSSV.HeaderText = "Mã SV";
            colMSSV.Name = "colMSSV";
            // 
            // colHoTen
            // 
            colHoTen.HeaderText = "Họ và Tên";
            colHoTen.Name = "colHoTen";
            // 
            // colNgaySinh
            // 
            colNgaySinh.HeaderText = "Ngày Sinh";
            colNgaySinh.Name = "colNgaySinh";
            // 
            // colGioiTinh
            // 
            colGioiTinh.HeaderText = "Giới Tính";
            colGioiTinh.Name = "colGioiTinh";
            // 
            // colNganh
            // 
            colNganh.HeaderText = "Khoa";
            colNganh.Name = "colNganh";
            // 
            // colDiem
            // 
            colDiem.HeaderText = "Điểm TB";
            colDiem.Name = "colDiem";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Navy;
            label9.Location = new Point(18, 540);
            label9.Name = "label9";
            label9.Size = new Size(103, 15);
            label9.TabIndex = 6;
            label9.Text = "Tổng số sinh viên:";
            // 
            // txtTong
            // 
            txtTong.AutoSize = true;
            txtTong.Location = new Point(132, 540);
            txtTong.Name = "txtTong";
            txtTong.Size = new Size(16, 15);
            txtTong.TabIndex = 7;
            txtTong.Text = "...";
            // 
            // FormQuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 572);
            Controls.Add(txtTong);
            Controls.Add(label9);
            Controls.Add(dgvKetQua);
            Controls.Add(txtTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThem);
            Controls.Add(panel1);
            Controls.Add(label8);
            Name = "FormQuanLySinhVien";
            Text = "Quản Lý Sinh Viên";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtHoTen;
        private Label label3;
        private TextBox txtMaSV;
        private Label label2;
        private DateTimePicker dtpNgaySinh;
        private Label label4;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private Label label6;
        private Label label5;
        private ComboBox lbNganh;
        private TextBox txtDiem;
        private Label label7;
        private Label label1;
        private Button btnThem;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label label8;
        private TextBox txtTimKiem;
        private DataGridView dgvKetQua;
        private Label label9;
        private DataGridViewTextBoxColumn colMSSV;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colNganh;
        private DataGridViewTextBoxColumn colDiem;
        private Label txtTong;
    }
}