namespace bai03_ungdungvetranhmini
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTools = new Panel();
            btnButVe = new Button();
            btnDuongThang = new Button();
            btnChuNhat = new Button();
            btnHinhTron = new Button();
            btnCucTay = new Button();
            lblMauVe = new Label();
            pnlMau = new Panel();
            btnChonMau = new Button();
            lblDoDay = new Label();
            trkDoDay = new TrackBar();
            lblGiaTri = new Label();
            btnXoaTatCa = new Button();
            btnLuuAnh = new Button();
            picCanvas = new PictureBox();
            pnlTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkDoDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            SuspendLayout();
            // 
            // pnlTools
            // 
            pnlTools.BackColor = Color.Gainsboro;
            pnlTools.Controls.Add(btnButVe);
            pnlTools.Controls.Add(btnDuongThang);
            pnlTools.Controls.Add(btnChuNhat);
            pnlTools.Controls.Add(btnHinhTron);
            pnlTools.Controls.Add(btnCucTay);
            pnlTools.Controls.Add(lblMauVe);
            pnlTools.Controls.Add(pnlMau);
            pnlTools.Controls.Add(btnChonMau);
            pnlTools.Controls.Add(lblDoDay);
            pnlTools.Controls.Add(trkDoDay);
            pnlTools.Controls.Add(lblGiaTri);
            pnlTools.Controls.Add(btnXoaTatCa);
            pnlTools.Controls.Add(btnLuuAnh);
            pnlTools.Dock = DockStyle.Left;
            pnlTools.Location = new Point(0, 0);
            pnlTools.Name = "pnlTools";
            pnlTools.Size = new Size(160, 505);
            pnlTools.TabIndex = 1;
            // 
            // btnButVe
            // 
            btnButVe.BackColor = Color.Black;
            btnButVe.ForeColor = Color.White;
            btnButVe.Location = new Point(12, 12);
            btnButVe.Name = "btnButVe";
            btnButVe.Size = new Size(136, 34);
            btnButVe.TabIndex = 0;
            btnButVe.Text = "Bút vẽ";
            btnButVe.UseVisualStyleBackColor = false;
            btnButVe.Click += btnButVe_Click_1;
            // 
            // btnDuongThang
            // 
            btnDuongThang.BackColor = Color.Black;
            btnDuongThang.ForeColor = Color.White;
            btnDuongThang.Location = new Point(12, 52);
            btnDuongThang.Name = "btnDuongThang";
            btnDuongThang.Size = new Size(136, 34);
            btnDuongThang.TabIndex = 1;
            btnDuongThang.Text = "Đường thẳng";
            btnDuongThang.UseVisualStyleBackColor = false;
            btnDuongThang.Click += btnDuongThang_Click_1;
            // 
            // btnChuNhat
            // 
            btnChuNhat.BackColor = Color.Black;
            btnChuNhat.ForeColor = Color.White;
            btnChuNhat.Location = new Point(12, 92);
            btnChuNhat.Name = "btnChuNhat";
            btnChuNhat.Size = new Size(136, 34);
            btnChuNhat.TabIndex = 2;
            btnChuNhat.Text = "Chữ nhật";
            btnChuNhat.UseVisualStyleBackColor = false;
            btnChuNhat.Click += btnChuNhat_Click_1;
            // 
            // btnHinhTron
            // 
            btnHinhTron.BackColor = Color.Black;
            btnHinhTron.ForeColor = Color.White;
            btnHinhTron.Location = new Point(12, 132);
            btnHinhTron.Name = "btnHinhTron";
            btnHinhTron.Size = new Size(136, 34);
            btnHinhTron.TabIndex = 3;
            btnHinhTron.Text = "Hình tròn";
            btnHinhTron.UseVisualStyleBackColor = false;
            btnHinhTron.Click += btnHinhTron_Click_1;
            // 
            // btnCucTay
            // 
            btnCucTay.BackColor = Color.Black;
            btnCucTay.ForeColor = Color.White;
            btnCucTay.Location = new Point(12, 172);
            btnCucTay.Name = "btnCucTay";
            btnCucTay.Size = new Size(136, 34);
            btnCucTay.TabIndex = 4;
            btnCucTay.Text = "Cục tẩy";
            btnCucTay.UseVisualStyleBackColor = false;
            btnCucTay.Click += btnCucTay_Click_1;
            // 
            // lblMauVe
            // 
            lblMauVe.AutoSize = true;
            lblMauVe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMauVe.ForeColor = Color.Black;
            lblMauVe.Location = new Point(12, 220);
            lblMauVe.Name = "lblMauVe";
            lblMauVe.Size = new Size(62, 19);
            lblMauVe.TabIndex = 5;
            lblMauVe.Text = "Màu vẽ:";
            // 
            // pnlMau
            // 
            pnlMau.BackColor = Color.Black;
            pnlMau.BorderStyle = BorderStyle.FixedSingle;
            pnlMau.Location = new Point(12, 245);
            pnlMau.Name = "pnlMau";
            pnlMau.Size = new Size(40, 35);
            pnlMau.TabIndex = 6;
            // 
            // btnChonMau
            // 
            btnChonMau.BackColor = Color.Black;
            btnChonMau.ForeColor = Color.White;
            btnChonMau.Location = new Point(65, 245);
            btnChonMau.Name = "btnChonMau";
            btnChonMau.Size = new Size(83, 35);
            btnChonMau.TabIndex = 7;
            btnChonMau.Text = "Chọn...";
            btnChonMau.UseVisualStyleBackColor = false;
            btnChonMau.Click += btnChonMau_Click_1;
            // 
            // lblDoDay
            // 
            lblDoDay.AutoSize = true;
            lblDoDay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDoDay.ForeColor = Color.Black;
            lblDoDay.Location = new Point(12, 295);
            lblDoDay.Name = "lblDoDay";
            lblDoDay.Size = new Size(86, 19);
            lblDoDay.TabIndex = 8;
            lblDoDay.Text = "Độ dày nét:";
            // 
            // trkDoDay
            // 
            trkDoDay.Location = new Point(8, 320);
            trkDoDay.Maximum = 20;
            trkDoDay.Minimum = 1;
            trkDoDay.Name = "trkDoDay";
            trkDoDay.Size = new Size(145, 45);
            trkDoDay.TabIndex = 9;
            trkDoDay.Value = 3;
            trkDoDay.Scroll += trkDoDay_Scroll_1;
            // 
            // lblGiaTri
            // 
            lblGiaTri.AutoSize = true;
            lblGiaTri.ForeColor = Color.Black;
            lblGiaTri.Location = new Point(12, 370);
            lblGiaTri.Name = "lblGiaTri";
            lblGiaTri.Size = new Size(56, 15);
            lblGiaTri.TabIndex = 10;
            lblGiaTri.Text = "Độ dày: 3";
            // 
            // btnXoaTatCa
            // 
            btnXoaTatCa.BackColor = Color.Crimson;
            btnXoaTatCa.ForeColor = Color.White;
            btnXoaTatCa.Location = new Point(12, 458);
            btnXoaTatCa.Name = "btnXoaTatCa";
            btnXoaTatCa.Size = new Size(136, 36);
            btnXoaTatCa.TabIndex = 11;
            btnXoaTatCa.Text = "Xóa tất cả";
            btnXoaTatCa.UseVisualStyleBackColor = false;
            btnXoaTatCa.Click += btnXoaTatCa_Click_1;
            // 
            // btnLuuAnh
            // 
            btnLuuAnh.BackColor = Color.SeaGreen;
            btnLuuAnh.ForeColor = Color.White;
            btnLuuAnh.Location = new Point(12, 407);
            btnLuuAnh.Name = "btnLuuAnh";
            btnLuuAnh.Size = new Size(136, 36);
            btnLuuAnh.TabIndex = 12;
            btnLuuAnh.Text = "Lưu ảnh";
            btnLuuAnh.UseVisualStyleBackColor = false;
            btnLuuAnh.Click += btnLuuAnh_Click_1;
            // 
            // picCanvas
            // 
            picCanvas.BackColor = Color.White;
            picCanvas.BorderStyle = BorderStyle.FixedSingle;
            picCanvas.Dock = DockStyle.Fill;
            picCanvas.Location = new Point(160, 0);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(740, 505);
            picCanvas.TabIndex = 0;
            picCanvas.TabStop = false;
            picCanvas.Paint += picCanvas_Paint;
            picCanvas.MouseDown += picCanvas_MouseDown;
            picCanvas.MouseMove += picCanvas_MouseMove;
            picCanvas.MouseUp += picCanvas_MouseUp;
            picCanvas.Resize += picCanvas_Resize;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 505);
            Controls.Add(picCanvas);
            Controls.Add(pnlTools);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ứng Dụng Vẽ Tranh Mini";
            pnlTools.ResumeLayout(false);
            pnlTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkDoDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTools;
        private PictureBox picCanvas;

        private Button btnButVe;
        private Button btnDuongThang;
        private Button btnChuNhat;
        private Button btnHinhTron;
        private Button btnCucTay;

        private Label lblMauVe;
        private Panel pnlMau;
        private Button btnChonMau;

        private Label lblDoDay;
        private TrackBar trkDoDay;
        private Label lblGiaTri;

        private Button btnLuuAnh;
        private Button btnXoaTatCa;
    }
}