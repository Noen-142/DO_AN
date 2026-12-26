using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_Ly_Chi_Tieu.Models
{
    public class NganSach
    {
        private int mangansach;
        private int madanhmuc;
        private int thang;
        private int nam;
        private decimal gioihan;

        public int MaNganSach
        {
            get {  return mangansach; } 
            set { mangansach = value; }
        }
        public int MaDanhMuc
        {
            get { return madanhmuc; }
            set { madanhmuc = value; }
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
            set {
                if (value < 0)
                    throw new ArgumentException("Hạn mức phải lớn hơn 0.");
                gioihan = value; 
            }
        }
        public NganSach()
        {
            mangansach = 0;
            madanhmuc = 0;
            thang = DateTime.Now.Month;
            nam = DateTime.Now.Year;
            gioihan = 1;
        }
        public NganSach(int mans, int madm,int thang,int nam,decimal gioihan)
        {
            MaNganSach = mans;
            MaDanhMuc = madm;
            Thang = thang;
            Nam = nam;
            GioiHan = gioihan;
        }
    }
}
