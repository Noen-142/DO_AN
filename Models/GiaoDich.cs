using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quan_Ly_Chi_Tieu.Models
{
    public class GiaoDich
    {
        private int magiaodich;
        private string loaigiaodich;
        private int madanhmuc;
        private decimal sotien;
        private DateTime ngaygiaodich;
        private string ghichu;

        public int MaGiaoDich
        {
            get { return magiaodich; }
            set { magiaodich = value; }
        }
        public string LoaiGiaoDich
        {
            get { return loaigiaodich; }
            set { loaigiaodich = value; }
        }
        public int MaDanhMuc
        {
            get { return madanhmuc; }
            set { madanhmuc = value; }
        }
        public decimal SoTien
        {
            get { return sotien; }
            set {
                if (value <= 0)
                {
                    throw new ArgumentException("Số tiền phải lớn hơn 0.");
                }
                sotien = value;
            }
        }
        public DateTime NgayGiaoDich
        {
            get { return ngaygiaodich; }
            set { ngaygiaodich = value; }
        }
        public string GhiChu
        {
            get { return ghichu; }
            set { ghichu = value ?? ""; }
        }
        public GiaoDich()
        {
            magiaodich = 0;
            loaigiaodich = "";
            madanhmuc = 0;
            sotien = 1;
            ngaygiaodich = DateTime.Now;
            ghichu = "";
        }
        public GiaoDich (int magd,string loaigd,int madm,decimal tien,DateTime ngaygd,string ghichu)
        {
            MaGiaoDich = magd;
            LoaiGiaoDich = loaigd;
            MaDanhMuc = madm;
            SoTien = tien;
            NgayGiaoDich=ngaygd;
            GhiChu=ghichu;
        }
    }
}
