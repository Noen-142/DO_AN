using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_Ly_Chi_Tieu.Models
{
    public class DuLieuUngDung
    {
        private List<GiaoDich> dsgiaodich;
        public List<DanhMuc> dsdanhmuc;
        public List<NganSach> dsngansach;
        
        public List<GiaoDich> DSGiaoDich { 
            get { return dsgiaodich; }
            set { dsgiaodich = value ?? new List<GiaoDich>(); }
        }
        public List<DanhMuc> DSDanhMuc
        {
            get { return dsdanhmuc; }
            set { dsdanhmuc = value ?? new List<DanhMuc>(); }
        }
        public List<NganSach> DSNganSach
        {
            get { return dsngansach; }
            set { dsngansach = value ?? new List<NganSach>(); }
        }
        public DuLieuUngDung()
        {
            dsgiaodich=new List<GiaoDich>();
            dsdanhmuc=new List<DanhMuc>();
            dsngansach=new List<NganSach>();
        }
    }
}
