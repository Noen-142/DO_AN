using Quan_Ly_Chi_Tieu.DAL;
using Quan_Ly_Chi_Tieu.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quan_Ly_Chi_Tieu.BLL
{
    public class QuanLy
    {
        private DuLieuUngDung data;
        private LuuTruJSON file;
        private string loikhoidong;

        public string LoiKhoiDong
        {
            get {  return loikhoidong; }
            private set {  loikhoidong = value; }
        }//priavte set chỉ cho phép đọc từ bên ngoài, chỉ BLL mới được gán giá trị

        private void Luu()
        {
            file.GhiTatCa(data);
        }
        private int MaMoi(IEnumerable<int> dsMa)
        {
            return dsMa.Any() ? dsMa.Max() + 1 : 1;
        }//Tạo mã định danh mới tự tăng (mã lớn nhất +1)
        private void TaoDanhMucMau()
        {//Tao Danh Mục có sẵn để test
            string[] chi = { "Ăn Uống", "Đi Lại", "Mua Sắm", "Hóa Đơn" };
            string[] thu = { "Lương", "Thưởng" };
            foreach (string t in chi)
                data.DSDanhMuc.Add(new DanhMuc(MaMoi(data.DSDanhMuc.Select(d => d.MaDanhMuc)),t,"Chi"));
            foreach (string t in thu)
                data.DSDanhMuc.Add(new DanhMuc(MaMoi(data.DSDanhMuc.Select(d => d.MaDanhMuc)), t, "Chi"));
        }
        public QuanLy() { 
            file=new LuuTruJSON();
            loikhoidong = "";
            try
            {
                data = file.DocTatCa();
            }
            catch(Exception ex)  
            {
                data = new DuLieuUngDung();//lỗi thì dùng dữ liệu rỗng
                loikhoidong = "Không đọc được dữ liệu: " + ex.Message;
                return;
            }
            if (data.DSDanhMuc.Count == 0)
            {
                TaoDanhMucMau();
                Luu();
            }
        }
        private bool LoaiHopLe(string loai)
        {
            return loai == "Thu" || loai == "Chi";
        }//Kiểm tra loại chỉ được là "Thu" hoặc "Chi"

        //--------------------------------------------------------Danh Mục---------------------------------------------------
        public List<DanhMuc> LayDanhMuc(string loai = null)
        {
            if (string.IsNullOrEmpty(loai))
                return data.DSDanhMuc.ToList();// ToList() trả về bản sao, tránh Form sửa trực tiếp
            return data.DSDanhMuc.Where(d => d.LoaiDanhMuc == loai).ToList();
        }

        public DanhMuc TimDanhMuc(int ma)
        {
            return data.DSDanhMuc.FirstOrDefault(d => d.MaDanhMuc == ma);
        }

        private bool TrungTenDanhMuc(string ten, string loai, int Maboqua)
        {//Kiểm tra tên danh mục đã bị trùng trong cùng một loại chưa
            return data.DSDanhMuc.Any(d => d.MaDanhMuc != Maboqua && d.LoaiDanhMuc == loai && string.Equals(d.TenDanhMuc, ten, StringComparison.OrdinalIgnoreCase));
        }//Ràng buộc: Không được trùng tên danh mục trong cùng một loại danh mục

        private bool DanhMucDangDung(int ma)
        {//Kiểm tra danh mục có đang được giao dịch hoặc ngân sách sử dụng không
            return data.DSGiaoDich.Any(g => g.MaDanhMuc == ma)
                || data.DSNganSach.Any(n => n.MaDanhMuc == ma);
        }//Ràng buộc: Không cho phép xóa danh mục đang được sử dụng bởi giao dịch hoặc ngân sách

        public bool ThemDanhMuc(string ten, string loai, out string loi)
        {
            loi = "";
            ten = (ten ?? "").Trim();// bỏ khoảng trắng thừa hai đầu; nếu null thì coi là rỗng
            if (ten == "") { 
                loi = "Tên danh mục không được để trống."; 
                return false; 
            }
            if (!LoaiHopLe(loai)) { 
                loi = "Loại danh mục phải là Thu hoặc Chi."; 
                return false; 
            }
            if (TrungTenDanhMuc(ten, loai, 0)) { 
                loi = "Danh mục này đã tồn tại."; 
                return false; 
            }
            int ma = MaMoi(data.DSDanhMuc.Select(d => d.MaDanhMuc));
            data.DSDanhMuc.Add(new DanhMuc(ma, ten, loai));
            Luu();
            return true;
        }
        public bool SuaDanhMuc(int ma, string ten, string loai, out string loi)
        {
            loi = "";
            DanhMuc dm = TimDanhMuc(ma);
            if (dm == null) { loi = "Không tìm thấy danh mục."; 
                return false; 
            }

            ten = (ten ?? "").Trim();
            if (ten == "") { 
                loi = "Tên danh mục không được để trống."; 
                return false; 
            }
            if (!LoaiHopLe(loai)) { 
                loi = "Loại danh mục phải là Thu hoặc Chi."; 
                return false; 
            }
            if (loai != dm.LoaiDanhMuc && DanhMucDangDung(ma))
            {
                loi = "Danh mục đang được sử dụng, không thể đổi loại.";
                return false;
            }
            if (TrungTenDanhMuc(ten, loai, ma)) { 
                loi = "Danh mục này đã tồn tại."; 
                return false; 
            }

            dm.TenDanhMuc = ten;
            dm.LoaiDanhMuc = loai;
            Luu();
            return true;
        }
        public bool XoaDanhMuc(int ma, out string loi)
        {
            loi = "";
            DanhMuc dm = TimDanhMuc(ma);
            if (dm == null) { loi = "Không tìm thấy danh mục."; return false; }
            if (DanhMucDangDung(ma))
            {
                loi = "Danh mục đang được dùng bởi giao dịch hoặc ngân sách. Hãy xử lý chúng trước.";
                return false;
            }
            data.DSDanhMuc.Remove(dm);
            Luu();
            return true;
        }

        //-------------------------------------------------------Giao Dịch----------------------------------------------------------------
        private bool KiemTraGiaoDich(string loai, int maDM, decimal soTien, DateTime ngay, out string loi)
        {//Kiểm tra các ràng buộc
            loi = "";
            if (!LoaiHopLe(loai)) { 
                loi = "Loại giao dịch phải là Thu hoặc Chi."; 
                return false; 
            }
            if (soTien <= 0) { 
                loi = "Số tiền phải lớn hơn 0."; 
                return false; 
            }
            if (ngay.Date > DateTime.Today) { 
                loi = "Ngày giao dịch không được lớn hơn ngày hiện tại."; 
                return false; 
            }
            DanhMuc dm = TimDanhMuc(maDM);
            if (dm == null) { 
                loi = "Vui lòng chọn danh mục hợp lệ."; 
                return false; 
            }
            if (dm.LoaiDanhMuc != loai) { 
                loi = "Loại giao dịch không khớp với loại danh mục."; 
                return false; 
            }
            return true;
        }
        public bool ThemGiaoDich(string loai, int maDM, decimal soTien, DateTime ngay, string ghiChu, out string loi)
        {
            if (!KiemTraGiaoDich(loai, maDM, soTien, ngay, out loi)) 
                return false;

            int ma = MaMoi(data.DSGiaoDich.Select(g => g.MaGiaoDich));
            data.DSGiaoDich.Add(new GiaoDich(ma, loai, maDM, soTien, ngay.Date, ghiChu));   // .Date: chỉ lưu phần ngày, bỏ giờ phút
            Luu();
            return true;
        }
        public bool SuaGiaoDich(int ma, string loai, int maDM, decimal soTien, DateTime ngay, string ghiChu, out string loi)
        {
            GiaoDich gd = data.DSGiaoDich.FirstOrDefault(g => g.MaGiaoDich == ma);
            if (gd == null) { 
                loi = "Không tìm thấy giao dịch."; 
                return false; 
            }
            if (!KiemTraGiaoDich(loai, maDM, soTien, ngay, out loi)) 
                return false;

            gd.LoaiGiaoDich = loai;
            gd.MaDanhMuc = maDM;
            gd.SoTien = soTien;
            gd.NgayGiaoDich = ngay.Date;
            gd.GhiChu = ghiChu;
            Luu();
            return true;
        }

        public bool XoaGiaoDich(int ma, out string loi)
        {
            loi = "";
            GiaoDich gd = data.DSGiaoDich.FirstOrDefault(g => g.MaGiaoDich == ma);
            if (gd == null) { 
                loi = "Không tìm thấy giao dịch."; 
                return false; 
            }
            data.DSGiaoDich.Remove(gd);
            Luu();
            return true;
        }
        public string TenDanhMuc(int ma)
        {//Đổi mã danh mục thành tên danh mục để hiển thị lên bảng
            DanhMuc dm = TimDanhMuc(ma);
            return dm == null ? "(đã xóa)" : dm.TenDanhMuc;
        }//Danh mục không còn tồn tại trả về "đã xóa"

        public List<GiaoDich> LocGiaoDich(string tuKhoa, string loai, int maDM, DateTime? tuNgay, DateTime? denNgay)
        {
            IEnumerable<GiaoDich> kq = data.DSGiaoDich;

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string k = tuKhoa.Trim();
                kq = kq.Where(g => g.GhiChu.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (loai == "Thu" || loai == "Chi")
                kq = kq.Where(g => g.LoaiGiaoDich == loai);
            if (maDM > 0)
                kq = kq.Where(g => g.MaDanhMuc == maDM);
            if (tuNgay.HasValue)
                kq = kq.Where(g => g.NgayGiaoDich.Date >= tuNgay.Value.Date);
            if (denNgay.HasValue)
                kq = kq.Where(g => g.NgayGiaoDich.Date <= denNgay.Value.Date);

            return kq.OrderByDescending(g => g.NgayGiaoDich).ThenByDescending(g => g.MaGiaoDich).ToList();
        }

        public List<GiaoDich> LayGiaoDichGanDay(int soLuong)
        {
            return LocGiaoDich(null, null, 0, null, null).Take(soLuong).ToList();
        }
        //-------------------------------------Thống Kê----------------------------------------------------------------------
        public decimal TongThu(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            return LocGiaoDich(null, "Thu", 0, tuNgay, denNgay).Sum(g => g.SoTien);
        }

        public decimal TongChi(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            return LocGiaoDich(null, "Chi", 0, tuNgay, denNgay).Sum(g => g.SoTien);
        }

        public decimal SoDu(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            return TongThu(tuNgay, denNgay) - TongChi(tuNgay, denNgay);
        }

        public List<ThongKeDanhMuc> ThongKeTheoDanhMuc(DateTime? tuNgay, DateTime? denNgay)
        {
            return LocGiaoDich(null, null, 0, tuNgay, denNgay)
                .GroupBy(g => g.MaDanhMuc)
                .Select(nhom => new ThongKeDanhMuc
                {
                    TenDanhMuc = TenDanhMuc(nhom.Key),
                    LoaiDanhMuc = nhom.First().LoaiGiaoDich,
                    TongTien = nhom.Sum(g => g.SoTien)
                })
                .OrderBy(t => t.LoaiDanhMuc)
                .ThenByDescending(t => t.TongTien)
                .ToList();
        }
        //--------------------------------------------------Ngân Sách-------------------------------------
        private bool KiemTraNganSach(int maDM, int thang, int nam, decimal gioiHan, int boQuaMa, out string loi)
        {
            loi = "";
            DanhMuc dm = TimDanhMuc(maDM);
            if (dm == null) { loi = "Vui lòng chọn danh mục."; 
                return false; 
            }
            if (dm.LoaiDanhMuc != "Chi") { 
                loi = "Ngân sách chỉ áp dụng cho danh mục Chi."; 
                return false; 
            }
            if (thang < 1 || thang > 12) { 
                loi = "Tháng phải từ 1 đến 12."; 
                return false; 
            }
            if (nam < 2000 || nam > 2100) { 
                loi = "Năm không hợp lệ."; 
                return false; 
            }
            if (gioiHan <= 0) { 
                loi = "Hạn mức phải lớn hơn 0."; 
                return false; 
            }
            if (data.DSNganSach.Any(n => n.MaNganSach != boQuaMa && n.MaDanhMuc == maDM && n.Thang == thang && n.Nam == nam))
            {
                loi = "Đã có ngân sách cho danh mục này trong tháng " + thang + "/" + nam + ".";
                return false;
            }
            return true;
        }

        public bool ThemNganSach(int maDM, int thang, int nam, decimal gioiHan, out string loi)
        {
            if (!KiemTraNganSach(maDM, thang, nam, gioiHan, 0, out loi)) 
                return false;

            int ma = MaMoi(data.DSNganSach.Select(n => n.MaNganSach));
            data.DSNganSach.Add(new NganSach(ma, maDM, thang, nam, gioiHan));
            Luu();
            return true;
        }

        public bool SuaNganSach(int ma, int maDM, int thang, int nam, decimal gioiHan, out string loi)
        {
            NganSach ns = data.DSNganSach.FirstOrDefault(n => n.MaNganSach == ma);
            if (ns == null) { 
                loi = "Không tìm thấy ngân sách."; 
                return false; 
            }
            if (!KiemTraNganSach(maDM, thang, nam, gioiHan, ma, out loi)) 
                return false;

            ns.MaDanhMuc = maDM;
            ns.Thang = thang;
            ns.Nam = nam;
            ns.GioiHan = gioiHan;
            Luu();
            return true;
        }

        public bool XoaNganSach(int ma, out string loi)
        {
            loi = "";
            NganSach ns = data.DSNganSach.FirstOrDefault(n => n.MaNganSach == ma);
            if (ns == null) { loi = "Không tìm thấy ngân sách."; return false; }
            data.DSNganSach.Remove(ns);
            Luu();
            return true;
        }

        public decimal TinhDaChi(int maDM, int thang, int nam)
        {
            return data.DSGiaoDich.Where(g => g.LoaiGiaoDich == "Chi" && g.MaDanhMuc == maDM && g.NgayGiaoDich.Month == thang && g.NgayGiaoDich.Year == nam).Sum(g => g.SoTien);
        }

        public List<NganSachChiTiet> LayNganSachChiTiet()
        {
            return data.DSNganSach.OrderByDescending(n => n.Nam).ThenByDescending(n => n.Thang).Select(n =>
                {
                    decimal daChi = TinhDaChi(n.MaDanhMuc, n.Thang, n.Nam);
                    return new NganSachChiTiet
                    {
                        MaNganSach = n.MaNganSach,
                        TenDanhMuc = TenDanhMuc(n.MaDanhMuc),
                        Thang = n.Thang,
                        Nam = n.Nam,
                        GioiHan = n.GioiHan,
                        DaChi = daChi,
                        ConLai = n.GioiHan - daChi,
                        TrangThai = daChi > n.GioiHan ? "Vượt ngân sách" : "Trong hạn mức"
                    };
                })
                .ToList();
        }

        public string KiemTraVuotNganSach(int maDM, DateTime ngay)
        {
            NganSach ns = data.DSNganSach.FirstOrDefault(n =>
                n.MaDanhMuc == maDM && n.Thang == ngay.Month && n.Nam == ngay.Year);
            if (ns == null) return "";                          // chưa đặt ngân sách thì không cảnh báo

            decimal daChi = TinhDaChi(maDM, ns.Thang, ns.Nam);
            if (daChi > ns.GioiHan)
                return "Cảnh báo: danh mục \"" + TenDanhMuc(maDM) + "\" đã vượt ngân sách tháng "
                       + ns.Thang + "/" + ns.Nam + " (" + (daChi - ns.GioiHan).ToString("N0") + " ₫).";
            return "";
        }

        //--------------------------------------------------------------Sao Lưu------------------------------------------------------------
        public bool SaoLuu(string thuMucDich, out string loi)
        {
            loi = "";
            try
            {
                Luu();
                file.SaoLuu(thuMucDich);
                return true;
            }
            catch (Exception ex)
            {
                loi = "Sao lưu thất bại: " + ex.Message;
                return false;
            }
        }

        private bool KiemTraDuLieu(DuLieuUngDung d, out string loi)
        {
            loi = "";

            //Mã định danh phải duy nhất
            if (d.DSDanhMuc.Select(x => x.MaDanhMuc).Distinct().Count() != d.DSDanhMuc.Count)
            { 
                loi = "Mã danh mục bị trùng."; 
                return false; 
            }
            if (d.DSGiaoDich.Select(x => x.MaGiaoDich).Distinct().Count() != d.DSGiaoDich.Count)
            { 
                loi = "Mã giao dịch bị trùng."; 
                return false; 
            }
            if (d.DSNganSach.Select(x => x.MaNganSach).Distinct().Count() != d.DSNganSach.Count)
            { 
                loi = "Mã ngân sách bị trùng."; 
                return false; 
            }

            //Danh mục
            foreach (DanhMuc dm in d.DSDanhMuc)
            {
                if (string.IsNullOrWhiteSpace(dm.TenDanhMuc))
                {
                    loi = "Có danh mục bị trống tên.";
                    return false;
                }
                if (!LoaiHopLe(dm.LoaiDanhMuc))
                {
                    loi = "Danh mục \"" + dm.TenDanhMuc + "\" có loại không hợp lệ.";
                    return false;
                }
            }
            // Trùng tên trong cùng loại: gom nhóm theo "loại|tên", nhóm nào có hơn 1 phần tử là trùng
            var trung = d.DSDanhMuc.GroupBy(x => x.LoaiDanhMuc + "|" + x.TenDanhMuc.Trim().ToLower())
                                   .Any(nhom => nhom.Count() > 1);
            if (trung) { 
                loi = "Có danh mục trùng tên trong cùng loại."; 
                return false; 
            }

            //Giao dịch
            foreach (GiaoDich g in d.DSGiaoDich)
            {
                DanhMuc dm = d.DSDanhMuc.FirstOrDefault(x => x.MaDanhMuc == g.MaDanhMuc);
                if (dm == null)
                { 
                    loi = "Giao dịch " + g.MaGiaoDich + " tham chiếu danh mục không tồn tại."; 
                    return false; 
                }
                if (!LoaiHopLe(g.LoaiGiaoDich) || dm.LoaiDanhMuc != g.LoaiGiaoDich)
                { 
                    loi = "Giao dịch " + g.MaGiaoDich + " có loại không khớp danh mục."; 
                    return false; 
                }
                if (g.SoTien <= 0)
                { 
                    loi = "Giao dịch " + g.MaGiaoDich + " có số tiền không hợp lệ."; 
                    return false; 
                }
                if (g.NgayGiaoDich.Date > DateTime.Today)
                { 
                    loi = "Giao dịch " + g.MaGiaoDich + " có ngày trong tương lai."; 
                    return false; 
                }
            }

            //Ngân sách
            foreach (NganSach n in d.DSNganSach)
            {
                DanhMuc dm = d.DSDanhMuc.FirstOrDefault(x => x.MaDanhMuc == n.MaDanhMuc);
                if (dm == null || dm.LoaiDanhMuc != "Chi")
                { 
                    loi = "Ngân sách " + n.MaNganSach + " không gắn với danh mục Chi hợp lệ."; 
                    return false; 
                }
                if (n.Thang < 1 || n.Thang > 12 || n.Nam < 2000 || n.Nam > 2100)
                { 
                    loi = "Ngân sách " + n.MaNganSach + " có tháng/năm không hợp lệ."; 
                    return false; 
                }
                if (n.GioiHan <= 0)
                { 
                    loi = "Ngân sách " + n.MaNganSach + " có hạn mức không hợp lệ."; 
                    return false; 
                }
            }
            if (d.DSNganSach.GroupBy(n => n.MaDanhMuc + "|" + n.Thang + "|" + n.Nam).Any(nhom => nhom.Count() > 1))
            { 
                loi = "Có ngân sách bị trùng danh mục, tháng và năm."; 
                return false; 
            }

            return true;
        }

        public bool KhoiPhuc(string thuMucNguon, out string loi)
        {
            loi = "";

            // Bước 1: kiểm tra đủ 3 file
            foreach (string ten in new[] { LuuTruJSON.FileGiaoDich, LuuTruJSON.FileDanhMuc, LuuTruJSON.FileNganSach })
            {
                if (!File.Exists(Path.Combine(thuMucNguon, ten)))
                {
                    loi = "Thư mục thiếu file " + ten + ".";
                    return false;
                }
            }

            // Bước 2: đọc vào biến tạm; sai định dạng JSON sẽ bị bắt lỗi ở đây
            DuLieuUngDung moi;
            try
            {
                moi = file.DocTuThuMuc(thuMucNguon);
            }
            catch (Exception ex)
            {
                loi = "File sao lưu sai định dạng: " + ex.Message;
                return false;
            }

            // Bước 3: kiểm tra nội dung
            if (!KiemTraDuLieu(moi, out loi)) 
                return false;

            // Bước 4: hợp lệ rồi mới thay dữ liệu hiện tại
            data = moi;
            Luu();
            return true;
        }
        //-----------------Xuất Báo Cáo CVS-------------------------------------
        // Bọc ô trong dấu nháy kép và nhân đôi dấu nháy bên trong,
        //để ghi chú có dấu phẩy không làm lệch cột
        private string CsvO(string s)
        {
            return "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
        }
        // Xuất lịch sử giao dịch trong khoảng ngày ra file CSV, kèm dòng tổng thu, tổng chi, chênh lệch.
        // Dùng UTF-8 có BOM để Excel đọc đúng tiếng Việt.
        public bool XuatBaoCaoCSV(string duongDan, DateTime tuNgay, DateTime denNgay, out string loi)
        {
            loi = "";
            try
            {
                List<GiaoDich> ds = LocGiaoDich(null, null, 0, tuNgay, denNgay);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Mã,Ngày,Loại,Danh mục,Số tiền,Ghi chú");
                foreach (GiaoDich g in ds)
                {
                    sb.AppendLine(g.MaGiaoDich + ","
                        + g.NgayGiaoDich.ToString("dd/MM/yyyy") + ","
                        + g.LoaiGiaoDich + ","
                        + CsvO(TenDanhMuc(g.MaDanhMuc)) + ","
                        + g.SoTien.ToString("0") + ","
                        + CsvO(g.GhiChu));
                }
                sb.AppendLine();
                sb.AppendLine(",,,Tổng thu," + TongThu(tuNgay, denNgay).ToString("0") + ",");
                sb.AppendLine(",,,Tổng chi," + TongChi(tuNgay, denNgay).ToString("0") + ",");
                sb.AppendLine(",,,Chênh lệch," + SoDu(tuNgay, denNgay).ToString("0") + ",");

                File.WriteAllText(duongDan, sb.ToString(), new UTF8Encoding(true));
                return true;
            }
            catch (Exception ex)
            {
                loi = "Xuất CSV thất bại: " + ex.Message;   // thường do file đang mở trong Excel
                return false;
            }
        }
    }
}