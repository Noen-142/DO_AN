using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_Ly_Chi_Tieu.Models
{
    public class NganSachChiTiet
    {
        private int mangansach;
        private string tendanhmuc;
        private int thang;
        private int nam;
        private decimal gioihan;
        private decimal dachi;
        private decimal conlai;
        private string trangthai;

        public int MaNganSach
        {
            get { return mangansach; }
            set { mangansach = value; }
        }
        public string TenDanhMuc
        {
            get { return tendanhmuc; }
            set { tendanhmuc = value; }
        }
        public int Thang
        {
            get { return thang; }
            set { thang = value; }
        }
        public int Nam
        {
            get { return nam; }
            set { nam = value; }
        }
        public decimal GioiHan
        {
            get { return gioihan; }
            set { gioihan = value; }
        }
        public decimal DaChi
        {
            get { return dachi; }
            set { dachi = value; }
        }
        public decimal ConLai
        {
            get { return conlai; }
            set { conlai = value; }
        }
        public string TrangThai
        {
            get { return trangthai; }
            set { trangthai = value; }
        }

        public NganSachChiTiet()
        {
            mangansach = 0;
            tendanhmuc = "";
            thang = DateTime.Now.Month;
            nam = DateTime.Now.Year;
            gioihan = 0;
            dachi = 0;
            conlai = 0;
            trangthai = "";
        }

        public NganSachChiTiet(int mans, string tendm, int thang, int nam,
                               decimal gioihan, decimal dachi, decimal conlai, string trangthai)
        {
            MaNganSach = mans;
            TenDanhMuc = tendm;
            Thang = thang;
            Nam = nam;
            GioiHan = gioihan;
            DaChi = dachi;
            ConLai = conlai;
            TrangThai = trangthai;
        }
    }

    public class ThongKeDanhMuc
    {
        private string tendanhmuc;
        private string loaidanhmuc;
        private decimal tongtien;

        public string TenDanhMuc
        {
            get { return tendanhmuc; }
            set { tendanhmuc = value; }
        }
        public string LoaiDanhMuc
        {
            get { return loaidanhmuc; }
            set { loaidanhmuc = value; }
        }
        public decimal TongTien
        {
            get { return tongtien; }
            set { tongtien = value; }
        }

        public ThongKeDanhMuc()
        {
            tendanhmuc = "";
            loaidanhmuc = "";
            tongtien = 0;
        }

        public ThongKeDanhMuc(string tendm, string loaidm, decimal tong)
        {
            TenDanhMuc = tendm;
            LoaiDanhMuc = loaidm;
            TongTien = tong;
        }
    }
}
