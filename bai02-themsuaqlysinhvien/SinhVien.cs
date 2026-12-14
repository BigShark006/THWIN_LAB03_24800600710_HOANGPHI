using System;
using System.Collections.Generic;
using System.Text;

namespace bai02_themsuaqlysinhvien
{
    public class SinhVien
    {
        public SinhVien(string maSV, string hoTen, DateTime ngaySinh, string gioiTinh, string khoa, double? diemTB)
        {
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            Khoa = khoa;
            DiemTB = diemTB;
        }

        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "Nam";
        public string Khoa { get; set; } = "";
        public double? DiemTB { get; set; }
    }
}
