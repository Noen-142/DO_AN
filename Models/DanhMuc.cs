using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_Ly_Chi_Tieu.Models
{
    public class DanhMuc
    {
        private int madanhmuc;
        private string tendanhmuc;
        private string loaidanhmuc;

        public int MaDanhMuc
        {
            get { return madanhmuc; }
            set { madanhmuc = value; }
        }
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
        public DanhMuc()
        {
            madanhmuc = 0;
            tendanhmuc = "";
            loaidanhmuc = "";
        }
        public DanhMuc(int madm, string tendm, string loaidm) {
            MaDanhMuc = madm;
            TenDanhMuc = tendm;
            LoaiDanhMuc = loaidm;
        }
        public override string ToString()
        {// Để ComboBox hiển thị tên danh mục thay vì tên lớp
            return tendanhmuc;
        }
    }
}
