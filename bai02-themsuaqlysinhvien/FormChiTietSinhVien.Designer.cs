namespace bai02_themsuaqlysinhvien
{
    partial class FormChiTietSinhVien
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtMaSV = new TextBox();
            txtHoTen = new TextBox();
            txtDiemTB = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            cboKhoa = new ComboBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 33);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã SV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 68);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 0;
            label2.Text = "Họ và tên:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 108);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 0;
            label3.Text = "Ngày sinh:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 147);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 0;
            label4.Text = "Giới tính:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 185);
            label5.Name = "label5";
            label5.Size = new Size(37, 15);
            label5.TabIndex = 0;
            label5.Text = "Khoa:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 224);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 0;
            label6.Text = "Điểm TB:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(112, 30);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(225, 23);
            txtMaSV.TabIndex = 1;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(112, 65);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(225, 23);
            txtHoTen.TabIndex = 1;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(112, 221);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(138, 23);
            txtDiemTB.TabIndex = 1;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(112, 102);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(97, 23);
            dtpNgaySinh.TabIndex = 2;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(115, 145);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(209, 147);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 3;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Items.AddRange(new object[] { "Công nghệ thông tin", "Khoa học dữ liệu", "Trí tuệ nhân tạo", "An ninh mạng" });
            cboKhoa.Location = new Point(112, 182);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(225, 23);
            cboKhoa.TabIndex = 4;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.Chartreuse;
            btnLuu.Location = new Point(65, 276);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(101, 53);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = SystemColors.AppWorkspace;
            btnHuy.Location = new Point(209, 276);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(101, 53);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // FormChiTietSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(371, 360);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(cboKhoa);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(dtpNgaySinh);
            Controls.Add(txtDiemTB);
            Controls.Add(txtHoTen);
            Controls.Add(txtMaSV);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormChiTietSinhVien";
            Text = "Thêm sinh viên mới";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtDiemTB;
        private DateTimePicker dtpNgaySinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private ComboBox cboKhoa;
        private Button btnLuu;
        private Button btnHuy;
    }
}