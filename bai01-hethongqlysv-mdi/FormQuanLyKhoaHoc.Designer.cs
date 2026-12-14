namespace bai01_hethongqlysv_mdi
{
    partial class FormQuanLyKhoaHoc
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
            txtMakhoa = new TextBox();
            label2 = new Label();
            txtTenkhoa = new TextBox();
            label3 = new Label();
            nudSotinchi = new NumericUpDown();
            btnThem = new Button();
            label4 = new Label();
            dgvKhoaHoc = new DataGridView();
            colMakhoa = new DataGridViewTextBoxColumn();
            colTenkhoa = new DataGridViewTextBoxColumn();
            colSotinchi = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)nudSotinchi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoaHoc).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 18);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã khóa học:";
            // 
            // txtMakhoa
            // 
            txtMakhoa.Location = new Point(119, 15);
            txtMakhoa.Name = "txtMakhoa";
            txtMakhoa.Size = new Size(311, 23);
            txtMakhoa.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 63);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 2;
            label2.Text = "Tên khóa học:";
            // 
            // txtTenkhoa
            // 
            txtTenkhoa.Location = new Point(119, 55);
            txtTenkhoa.Name = "txtTenkhoa";
            txtTenkhoa.Size = new Size(311, 23);
            txtTenkhoa.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 110);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 2;
            label3.Text = "Số tín chỉ:";
            // 
            // nudSotinchi
            // 
            nudSotinchi.Location = new Point(119, 102);
            nudSotinchi.Name = "nudSotinchi";
            nudSotinchi.Size = new Size(120, 23);
            nudSotinchi.TabIndex = 4;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Lime;
            btnThem.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(292, 90);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(138, 40);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(34, 155);
            label4.Name = "label4";
            label4.Size = new Size(119, 15);
            label4.TabIndex = 2;
            label4.Text = "Danh sách khóa học:";
            // 
            // dgvKhoaHoc
            // 
            dgvKhoaHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoaHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoaHoc.Columns.AddRange(new DataGridViewColumn[] { colMakhoa, colTenkhoa, colSotinchi });
            dgvKhoaHoc.Location = new Point(34, 183);
            dgvKhoaHoc.Name = "dgvKhoaHoc";
            dgvKhoaHoc.Size = new Size(396, 225);
            dgvKhoaHoc.TabIndex = 6;
            // 
            // colMakhoa
            // 
            colMakhoa.HeaderText = "Mã Khóa";
            colMakhoa.Name = "colMakhoa";
            // 
            // colTenkhoa
            // 
            colTenkhoa.HeaderText = "Tên Khóa";
            colTenkhoa.Name = "colTenkhoa";
            // 
            // colSotinchi
            // 
            colSotinchi.HeaderText = "Số Tín Chỉ";
            colSotinchi.Name = "colSotinchi";
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 450);
            Controls.Add(dgvKhoaHoc);
            Controls.Add(btnThem);
            Controls.Add(nudSotinchi);
            Controls.Add(txtTenkhoa);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtMakhoa);
            Controls.Add(label1);
            Name = "FormQuanLyKhoaHoc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormQuanLyKhoaHoc";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)nudSotinchi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoaHoc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMakhoa;
        private Label label2;
        private TextBox txtTenkhoa;
        private Label label3;
        private NumericUpDown nudSotinchi;
        private Button btnThem;
        private NumericUpDown numericUpDown1;
        private Button button1;
        private Label label4;
        private DataGridView dgvKhoaHoc;
        private DataGridViewTextBoxColumn colMakhoa;
        private DataGridViewTextBoxColumn colTenkhoa;
        private DataGridViewTextBoxColumn colSotinchi;
    }
}