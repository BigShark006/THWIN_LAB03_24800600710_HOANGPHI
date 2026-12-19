using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace bai03_ungdungvetranhmini
{
    public partial class Form1 : Form
    {
        private enum CongCu { ButVe, DuongThang, ChuNhat, HinhTron, CucTay }

        private CongCu congCu = CongCu.ButVe;
        private int doDay = 3;
        private Color mauVe = Color.Black;

        private bool dangVe = false;
        private Point diemDau;      // điểm bắt đầu khi nhấn chuột
        private Point diemTruoc;    // điểm trước đó (dùng cho bút vẽ / cục tẩy)
        private Point diemHienTai;  // điểm hiện tại (dùng để xem trước hình)

        private Bitmap bmp = null!;

        public Form1()
        {
            InitializeComponent();
            KhoiTaoCanvas();
            CapNhatNutCongCu();
        }

        // ================= CANVAS =================

        private void KhoiTaoCanvas()
        {
            int w = Math.Max(picCanvas.ClientSize.Width, 1);
            int h = Math.Max(picCanvas.ClientSize.Height, 1);
            bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
            }
            picCanvas.Image = bmp;
        }

        // Khi cửa sổ phóng to, mở rộng bitmap nhưng giữ lại nét đã vẽ
        private void picCanvas_Resize(object? sender, EventArgs e)
        {
            if (bmp == null) return;

            int w = Math.Max(picCanvas.ClientSize.Width, bmp.Width);
            int h = Math.Max(picCanvas.ClientSize.Height, bmp.Height);
            if (w == bmp.Width && h == bmp.Height) return;

            Bitmap bmpMoi = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmpMoi))
            {
                g.Clear(Color.White);
                g.DrawImage(bmp, 0, 0);
            }

            Bitmap cu = bmp;
            bmp = bmpMoi;
            picCanvas.Image = bmp;
            cu.Dispose();
        }

        // ================= TIỆN ÍCH =================

        private Pen TaoButVe(Color mau, float doDayNet)
        {
            Pen pen = new Pen(mau, doDayNet);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;
            return pen;
        }

        private static Rectangle LayHinhChuNhat(Point a, Point b)
        {
            return new Rectangle(
                Math.Min(a.X, b.X),
                Math.Min(a.Y, b.Y),
                Math.Abs(a.X - b.X),
                Math.Abs(a.Y - b.Y));
        }

        private void VeHinh(Graphics g, Pen pen, CongCu cc, Point a, Point b)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            switch (cc)
            {
                case CongCu.DuongThang:
                    g.DrawLine(pen, a, b);
                    break;
                case CongCu.ChuNhat:
                    g.DrawRectangle(pen, LayHinhChuNhat(a, b));
                    break;
                case CongCu.HinhTron:
                    g.DrawEllipse(pen, LayHinhChuNhat(a, b));
                    break;
            }
        }

        private void CapNhatNutCongCu()
        {
            Button[] cacNut = { btnButVe, btnDuongThang, btnChuNhat, btnHinhTron, btnCucTay };
            foreach (Button nut in cacNut)
            {
                nut.BackColor = Color.Black;
            }

            switch (congCu)
            {
                case CongCu.ButVe: btnButVe.BackColor = Color.DodgerBlue; break;
                case CongCu.DuongThang: btnDuongThang.BackColor = Color.DodgerBlue; break;
                case CongCu.ChuNhat: btnChuNhat.BackColor = Color.DodgerBlue; break;
                case CongCu.HinhTron: btnHinhTron.BackColor = Color.DodgerBlue; break;
                case CongCu.CucTay: btnCucTay.BackColor = Color.DodgerBlue; break;
            }
        }

        // ================= CHỌN CÔNG CỤ =================

        private void btnButVe_Click_1(object? sender, EventArgs e)
        {
            congCu = CongCu.ButVe;
            CapNhatNutCongCu();
        }

        private void btnDuongThang_Click_1(object? sender, EventArgs e)
        {
            congCu = CongCu.DuongThang;
            CapNhatNutCongCu();
        }

        private void btnChuNhat_Click_1(object? sender, EventArgs e)
        {
            congCu = CongCu.ChuNhat;
            CapNhatNutCongCu();
        }

        private void btnHinhTron_Click_1(object? sender, EventArgs e)
        {
            congCu = CongCu.HinhTron;
            CapNhatNutCongCu();
        }

        private void btnCucTay_Click_1(object? sender, EventArgs e)
        {
            congCu = CongCu.CucTay;
            CapNhatNutCongCu();
        }

        // ================= MÀU & ĐỘ DÀY =================

        private void btnChonMau_Click_1(object? sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                dlg.Color = mauVe;
                dlg.FullOpen = true;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    mauVe = dlg.Color;
                    pnlMau.BackColor = mauVe;
                }
            }
        }

        private void trkDoDay_Scroll_1(object? sender, EventArgs e)
        {
            doDay = trkDoDay.Value;
            lblGiaTri.Text = "Độ dày: " + doDay;
            pnlMau.BackColor = mauVe;
            picCanvas.Invalidate();
        }

        // ================= SỰ KIỆN CHUỘT =================

        private void picCanvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            dangVe = true;
            diemDau = e.Location;
            diemTruoc = e.Location;
            diemHienTai = e.Location;

            // Chấm một điểm khi bấm chuột (bút vẽ / cục tẩy)
            if (congCu == CongCu.ButVe || congCu == CongCu.CucTay)
            {
                VeNetLienTuc(e.Location);
            }
        }

        private void picCanvas_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!dangVe) return;

            diemHienTai = e.Location;

            if (congCu == CongCu.ButVe || congCu == CongCu.CucTay)
            {
                VeNetLienTuc(e.Location);
            }
            else
            {
                // Hình khối: chỉ vẽ xem trước trong sự kiện Paint
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!dangVe) return;
            dangVe = false;

            // Chốt hình khối vào bitmap
            if (congCu == CongCu.DuongThang || congCu == CongCu.ChuNhat || congCu == CongCu.HinhTron)
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (Pen pen = TaoButVe(mauVe, doDay))
                {
                    VeHinh(g, pen, congCu, diemDau, e.Location);
                }
            }

            picCanvas.Invalidate();
        }

        // Vẽ nét liền cho bút vẽ và cục tẩy
        private void VeNetLienTuc(Point diemMoi)
        {
            Color mau = (congCu == CongCu.CucTay) ? Color.White : mauVe;
            float doDayNet = (congCu == CongCu.CucTay) ? doDay * 3 : doDay;

            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen pen = TaoButVe(mau, doDayNet))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (diemTruoc == diemMoi)
                {
                    // Bấm chuột không di chuyển: vẽ một chấm tròn
                    using (SolidBrush brush = new SolidBrush(mau))
                    {
                        g.FillEllipse(brush,
                            diemMoi.X - doDayNet / 2f,
                            diemMoi.Y - doDayNet / 2f,
                            doDayNet, doDayNet);
                    }
                }
                else
                {
                    g.DrawLine(pen, diemTruoc, diemMoi);
                }
            }

            diemTruoc = diemMoi;
            picCanvas.Invalidate();
        }

        // Vẽ xem trước hình khối khi đang kéo chuột
        private void picCanvas_Paint(object? sender, PaintEventArgs e)
        {
            if (!dangVe) return;

            if (congCu == CongCu.DuongThang || congCu == CongCu.ChuNhat || congCu == CongCu.HinhTron)
            {
                using (Pen pen = TaoButVe(mauVe, doDay))
                {
                    VeHinh(e.Graphics, pen, congCu, diemDau, diemHienTai);
                }
            }
        }

        // ================= XÓA & LƯU =================

        private void btnXoaTatCa_Click_1(object? sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa toàn bộ bản vẽ?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes) return;

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
            }
            picCanvas.Invalidate();
        }

        private void btnLuuAnh_Click_1(object? sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg|Bitmap (*.bmp)|*.bmp";
                dlg.FileName = "tranh_ve";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                ImageFormat dinhDang = ImageFormat.Png;
                switch (dlg.FilterIndex)
                {
                    case 2: dinhDang = ImageFormat.Jpeg; break;
                    case 3: dinhDang = ImageFormat.Bmp; break;
                }

                try
                {
                    bmp.Save(dlg.FileName, dinhDang);
                    MessageBox.Show("Đã lưu ảnh thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể lưu ảnh: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}