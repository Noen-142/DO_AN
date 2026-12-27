using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_Ly_Chi_Tieu.BLL;
using Quan_Ly_Chi_Tieu.Models;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace Quan_Ly_Chi_Tieu
{
    public partial class frmMain : Form
    {
        private QuanLy bll;
        private int maDanhMucChon = 0;
        private int maGiaoDichChon = 0;
        private int maNganSachChon = 0;
        private bool dangLoc = false;
        public frmMain()
        {
            InitializeComponent();
            bll = new QuanLy();
        }
        private void LamMoiPanel(Panel p)
        {
            if (p == pnlTongQuan) NapTongQuan();
            else if (p == pnlGiaoDich) LamMoiBangGiaoDich();
            else if (p == pnlDanhMuc) NapDanhMuc();
            else if (p == pnlNganSach) NapNganSach();
            else if (p == pnlThongKe) NapThongKe();
            else if (p == pnlBaoCao) NapBaoCao();
        }
        private void HienPanel(Panel panelCanHien, string tieuDe)
        {
            // Phần đổi panel chạy trước, không phụ thuộc việc nạp dữ liệu
            foreach (Control c in pnlNoiDung.Controls)
            {
                if (c is Panel) c.Visible = false;
            }
            panelCanHien.Visible = true;
            panelCanHien.BringToFront();
            lblTieuDe.Text = tieuDe;

            // Nạp dữ liệu: nếu lỗi thì chỉ báo lỗi, panel vẫn đã đổi xong
            try
            {
                LamMoiPanel(panelCanHien);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp " + tieuDe + ":\n" + ex.Message, "Lỗi");
            }
        }
        private void btnGiaoDich_Click(object sender, EventArgs e)
        {
            HienPanel(pnlGiaoDich, "Quản ý Giao Dịch");
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            HienPanel(pnlDanhMuc, "Quản lý Danh Mục");
        }

        private void btnNganSach_Click(object sender, EventArgs e)
        {
            HienPanel(pnlNganSach, "Quản lý Ngân Sách");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            HienPanel(pnlThongKe, "Quản lý Thống Kê");
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            HienPanel(pnlBaoCao, "Báo Cáo");
        }

        private void btnSaoLuu_Click(object sender, EventArgs e)
        {
            HienPanel(pnlSaoLuu, "Sao Lưu");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        private void btnTongQuan_Click(object sender, EventArgs e)
        {
            HienPanel(pnlTongQuan, "Tổng Quan");
        }
        //----------------------------DANH MỤC------------------------------------

        // Nạp danh sách danh mục từ BLL lên bảng
        private void NapDanhMuc()
        {
            dgvDanhMuc.AutoGenerateColumns = true;
            dgvDanhMuc.DataSource = null;
            dgvDanhMuc.DataSource = bll.LayDanhMuc();

            dgvDanhMuc.Columns["MaDanhMuc"].HeaderText = "Mã";
            dgvDanhMuc.Columns["TenDanhMuc"].HeaderText = "Tên danh mục";
            dgvDanhMuc.Columns["LoaiDanhMuc"].HeaderText = "Loại";
            dgvDanhMuc.ClearSelection();
            CapNhatComboDanhMuc();
        }

        // Xóa trắng ô nhập, bỏ chọn dòng
        private void LamMoiDanhMuc()
        {
            txtTenDanhMuc.Clear();
            cboLoaiDanhMuc.SelectedIndex = 0;
            maDanhMucChon = 0;
            dgvDanhMuc.ClearSelection();
        }
        private void btnThemDM_Click(object sender, EventArgs e)
        {
            string loi;
            if (!bll.ThemDanhMuc(txtTenDanhMuc.Text, cboLoaiDanhMuc.Text, out loi))
            {
                MessageBox.Show(loi, "Không thể thêm");
                return;
            }
            NapDanhMuc();
            LamMoiDanhMuc();
        }

        private void btnSuaDM_Click(object sender, EventArgs e)
        {
            if (maDanhMucChon == 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa trên bảng.");
                return;
            }
            string loi;
            if (!bll.SuaDanhMuc(maDanhMucChon, txtTenDanhMuc.Text, cboLoaiDanhMuc.Text, out loi))
            {
                MessageBox.Show(loi, "Không thể sửa");
                return;
            }
            NapDanhMuc();
            LamMoiDanhMuc();
        }

        private void btnXoaDM_Click(object sender, EventArgs e)
        {
            if (maDanhMucChon == 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa trên bảng.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa danh mục này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi;
            if (!bll.XoaDanhMuc(maDanhMucChon, out loi))
            {
                MessageBox.Show(loi, "Không thể xóa");
                return;
            }
            NapDanhMuc();
            LamMoiDanhMuc();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                //Báo lỗi nếu lúc khởi động đọc file JSON bị hỏng
                if (bll.LoiKhoiDong != "")
                    MessageBox.Show(bll.LoiKhoiDong, "Cảnh báo");

                //Khởi tạo một lần cho từng panel (thứ tự quan trọng)
                cboLoaiDanhMuc.Items.Clear();
                cboLoaiDanhMuc.Items.AddRange(new object[] { "Thu", "Chi" });
                cboLoaiDanhMuc.SelectedIndex = 0;

                KhoiTaoGiaoDich();      // ComboBox loại, ngày, MaxDate
                KhoiTaoNganSach();      // tháng/năm, combo danh mục Chi
                KhoiTaoThongKe();       // khoảng ngày mặc định cho Thống kê
                KhoiTaoBaoCao();        // khoảng ngày mặc định cho Báo cáo
                NapDanhMuc();           // nạp bảng danh mục (bên trong gọi CapNhatComboDanhMuc)

                HienPanel(pnlTongQuan, "Tổng quan");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo: " + ex.Message + "\n\n" + ex.StackTrace, "Lỗi");
            }
        }
        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;// bấm vào tiêu đề cột thì bỏ qua
            DanhMuc dm = dgvDanhMuc.Rows[e.RowIndex].DataBoundItem as DanhMuc;
            if (dm == null) return;

            maDanhMucChon = dm.MaDanhMuc;
            txtTenDanhMuc.Text = dm.TenDanhMuc;
            cboLoaiDanhMuc.SelectedItem = dm.LoaiDanhMuc;
        }

        //----------------------Giao Dịch-------------------------------------
        //Nạp ComboBox danh mục(ô lọc), thêm mục "Tất cả" (mã 0) ở đầu
        private void NapComboLocDanhMuc()
        {
            List<DanhMuc> ds = bll.LayDanhMuc();
            ds.Insert(0, new DanhMuc(0, "Tất cả", ""));
            cboLocDanhMuc.DataSource = ds;
        }

        //Nạp ComboBox danh mục(ô nhập liệu) theo loại đang chọn: Thu thì chỉ hiện danh mục
        private void NapComboDanhMucGiaoDich()
        {
            string loai = cboLoai.SelectedItem as string;
            cboDanhMuc.DataSource = bll.LayDanhMuc(loai);
        }
        private void CapNhatComboDanhMuc()
        {
            NapComboDanhMucGiaoDich();
            NapComboLocDanhMuc();
            NapComboDanhMucChi();
        }
        private void KhoiTaoGiaoDich()
        {
            cboLoai.Items.Clear();
            cboLoai.Items.AddRange(new object[] { "Thu", "Chi" });

            cboLocLoai.Items.Clear();
            cboLocLoai.Items.AddRange(new object[] { "Tất cả", "Thu", "Chi" });
            cboLocLoai.SelectedIndex = 0;

            // MaxDate = hôm nay để không chọn được ngày tương lai (ràng buộc 4.5.1a)
            dtpNgay.MaxDate = DateTime.Today;
            dtpTuNgay.MaxDate = DateTime.Today;
            dtpDenNgay.MaxDate = DateTime.Today;
            dtpNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Today;

            cboLoai.SelectedIndex = 1;      // mặc định "Chi", đồng thời nạp danh mục Chi
            dgvGiaoDich.Columns["colNgay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvGiaoDich.Columns["colSoTien"].DefaultCellStyle.Format = "N0";
            NapComboLocDanhMuc();
            LamMoiBangGiaoDich();
        }
        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            NapComboDanhMucGiaoDich();
        }
        private void HienGiaoDich(List<GiaoDich> ds)
        {
            dgvGiaoDich.Rows.Clear();
            foreach (GiaoDich gd in ds)
            {
                int dong = dgvGiaoDich.Rows.Add(
                    gd.MaGiaoDich,
                    gd.LoaiGiaoDich,
                    bll.TenDanhMuc(gd.MaDanhMuc),
                    gd.SoTien,
                    gd.NgayGiaoDich,
                    gd.GhiChu);

                dgvGiaoDich.Rows[dong].Tag = gd;    // giữ đối tượng gốc để lấy lại khi bấm vào dòng

                // Thu màu xanh, Chi màu đỏ
                dgvGiaoDich.Rows[dong].Cells["colSoTien"].Style.ForeColor =
                    gd.LoaiGiaoDich == "Thu" ? Color.FromArgb(46, 158, 91) : Color.FromArgb(229, 83, 75);
            }
            dgvGiaoDich.ClearSelection();
        }

    // Làm mới bảng: nếu đang lọc thì lọc lại, không thì hiện tất cả
        private void LamMoiBangGiaoDich()
        {
            if (dangLoc)
                ThucHienLoc();
            else
                HienGiaoDich(bll.LocGiaoDich(null, null, 0, null, null));
        }
        // Xóa trắng ô nhập, bỏ chọn dòng
        private void LamMoiNhapGiaoDich()
        {
            txtSoTien.Clear();
            txtGhiChu.Clear();
            dtpNgay.Value = DateTime.Today;
            maGiaoDichChon = 0;
            dgvGiaoDich.ClearSelection();
        }
        private bool DocSoTien(string chuoi, out decimal soTien)
        {
            string s = (chuoi ?? "").Replace(".", "").Replace(",", "").Replace(" ", "");
            return decimal.TryParse(s, out soTien);
        }
        private void btnThemGD_Click(object sender, EventArgs e)
        {
            decimal soTien;
            if (!DocSoTien(txtSoTien.Text, out soTien))
            {
                MessageBox.Show("Số tiền không hợp lệ, vui lòng nhập số.", "Không thể thêm");
                return;
            }
            DanhMuc dm = cboDanhMuc.SelectedItem as DanhMuc;
            if (dm == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục.", "Không thể thêm");
                return;
            }

            string loi;
            if (!bll.ThemGiaoDich(cboLoai.Text, dm.MaDanhMuc, soTien, dtpNgay.Value, txtGhiChu.Text, out loi))
            {
                MessageBox.Show(loi, "Không thể thêm");
                return;
            }

            LamMoiBangGiaoDich();
            LamMoiNhapGiaoDich();

            // Giao dịch Chi: kiểm tra có vượt ngân sách tháng đó không
            if (cboLoai.Text == "Chi")
            {
                string canhBao = bll.KiemTraVuotNganSach(dm.MaDanhMuc, dtpNgay.Value);
                if (canhBao != "")
                    MessageBox.Show(canhBao, "Cảnh báo ngân sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnSuaGD_Click(object sender, EventArgs e)
        {
            if (maGiaoDichChon == 0)
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần sửa trên bảng.");
                return;
            }
            decimal soTien;
            if (!DocSoTien(txtSoTien.Text, out soTien))
            {
                MessageBox.Show("Số tiền không hợp lệ, vui lòng nhập số.", "Không thể sửa");
                return;
            }
            DanhMuc dm = cboDanhMuc.SelectedItem as DanhMuc;
            if (dm == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục.", "Không thể sửa");
                return;
            }

            string loi;
            if (!bll.SuaGiaoDich(maGiaoDichChon, cboLoai.Text, dm.MaDanhMuc, soTien, dtpNgay.Value, txtGhiChu.Text, out loi))
            {
                MessageBox.Show(loi, "Không thể sửa");
                return;
            }

            LamMoiBangGiaoDich();
            LamMoiNhapGiaoDich();

            if (cboLoai.Text == "Chi")
            {
                string canhBao = bll.KiemTraVuotNganSach(dm.MaDanhMuc, dtpNgay.Value);
                if (canhBao != "")
                    MessageBox.Show(canhBao, "Cảnh báo ngân sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaGD_Click(object sender, EventArgs e)
        {
            if (maGiaoDichChon == 0)
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần xóa trên bảng.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa giao dịch này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi;
            if (!bll.XoaGiaoDich(maGiaoDichChon, out loi))
            {
                MessageBox.Show(loi, "Không thể xóa");
                return;
            }
            LamMoiBangGiaoDich();
            LamMoiNhapGiaoDich();
        }

        private void btnLamMoiGD_Click(object sender, EventArgs e)
        {
            LamMoiNhapGiaoDich();
        }

        private void ThucHienLoc()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày.", "Lọc dữ liệu");
                return;
            }

            string loai = cboLocLoai.Text == "Tất cả" ? null : cboLocLoai.Text;
            DanhMuc dm = cboLocDanhMuc.SelectedItem as DanhMuc;
            int maDM = dm == null ? 0 : dm.MaDanhMuc;

            HienGiaoDich(bll.LocGiaoDich(txtTimKiem.Text, loai, maDM, dtpTuNgay.Value, dtpDenNgay.Value));
        }

        private void btnLocGD_Click(object sender, EventArgs e)
        {
            dangLoc = true;
            ThucHienLoc();
        }

        private void dgvGiaoDich_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            GiaoDich gd = dgvGiaoDich.Rows[e.RowIndex].Tag as GiaoDich;
            if (gd == null)
                return;

            maGiaoDichChon = gd.MaGiaoDich;

            cboLoai.SelectedItem = gd.LoaiGiaoDich;     // tự nạp lại danh mục đúng loại
            foreach (object item in cboDanhMuc.Items)
            {
                if (((DanhMuc)item).MaDanhMuc == gd.MaDanhMuc)
                {
                    cboDanhMuc.SelectedItem = item;
                    break;
                }
            }
            txtSoTien.Text = gd.SoTien.ToString("0");
            dtpNgay.Value = gd.NgayGiaoDich;
            txtGhiChu.Text = gd.GhiChu;
        }
        //----------------------------------Ngân Sách-------------------------------------------
        private void NapComboDanhMucChi()
        {
            cboDanhMucChi.DataSource = bll.LayDanhMuc("Chi");
        }
        private void CapNhatCanhBao()
        {
            var ds = bll.LayNganSachChiTiet().Where(x => x.TrangThai == "Vượt ngân sách" && x.Thang == DateTime.Today.Month && x.Nam == DateTime.Today.Year).ToList();

            if (ds.Count == 0)
                lblCanhBao.Text = "";
            else
                lblCanhBao.Text = "Cảnh báo: vượt ngân sách tháng này ở: "+ string.Join(", ", ds.Select(x => x.TenDanhMuc));
        }
        private void NapNganSach()
        {
            dgvNganSach.AutoGenerateColumns = true;
            dgvNganSach.DataSource = null;
            dgvNganSach.DataSource = bll.LayNganSachChiTiet();

            dgvNganSach.Columns["MaNganSach"].Visible = false;
            dgvNganSach.Columns["TenDanhMuc"].HeaderText = "Danh mục";
            dgvNganSach.Columns["Thang"].HeaderText = "Tháng";
            dgvNganSach.Columns["Nam"].HeaderText = "Năm";
            dgvNganSach.Columns["GioiHan"].HeaderText = "Hạn mức";
            dgvNganSach.Columns["DaChi"].HeaderText = "Đã chi";
            dgvNganSach.Columns["ConLai"].HeaderText = "Còn lại";
            dgvNganSach.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgvNganSach.Columns["GioiHan"].DefaultCellStyle.Format = "N0";
            dgvNganSach.Columns["DaChi"].DefaultCellStyle.Format = "N0";
            dgvNganSach.Columns["ConLai"].DefaultCellStyle.Format = "N0";

            //Dòng vượt ngân sách: chữ đỏ, đậm
            foreach (DataGridViewRow dong in dgvNganSach.Rows)
            {
                NganSachChiTiet ct = dong.DataBoundItem as NganSachChiTiet;
                if (ct != null && ct.TrangThai == "Vượt ngân sách")
                {
                    dong.DefaultCellStyle.ForeColor = Color.FromArgb(229, 83, 75);
                    dong.DefaultCellStyle.Font = new Font(dgvNganSach.Font, FontStyle.Bold);
                }
            }
            dgvNganSach.ClearSelection();
            CapNhatCanhBao();
        }
        private void KhoiTaoNganSach()
        {
            nudThang.Minimum = 1;
            nudThang.Maximum = 12;
            nudThang.Value = DateTime.Today.Month;

            nudNam.Minimum = 2000;
            nudNam.Maximum = 2100;
            nudNam.Value = DateTime.Today.Year;

            NapComboDanhMucChi();
        }
        private void LamMoiNhapNganSach()
        {
            txtGioiHan.Clear();
            nudThang.Value = DateTime.Today.Month;
            nudNam.Value = DateTime.Today.Year;
            maNganSachChon = 0;
            dgvNganSach.ClearSelection();
        }
        private void dgvNganSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) 
                return;
            NganSachChiTiet ct = dgvNganSach.Rows[e.RowIndex].DataBoundItem as NganSachChiTiet;
            if (ct == null) 
                return;

            maNganSachChon = ct.MaNganSach;
            nudThang.Value = ct.Thang;
            nudNam.Value = ct.Nam;
            txtGioiHan.Text = ct.GioiHan.ToString("0");

            foreach (object item in cboDanhMucChi.Items)
            {
                if (((DanhMuc)item).TenDanhMuc == ct.TenDanhMuc)
                {
                    cboDanhMucChi.SelectedItem = item;
                    break;
                }
            }
        }

        private void btnThemNS_Click(object sender, EventArgs e)
        {
            decimal gioiHan;
            if (!DocSoTien(txtGioiHan.Text, out gioiHan))
            {
                MessageBox.Show("Hạn mức không hợp lệ, vui lòng nhập số.", "Không thể thêm");
                return;
            }
            DanhMuc dm = cboDanhMucChi.SelectedItem as DanhMuc;
            if (dm == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục.", "Không thể thêm");
                return;
            }

            string loi;
            if (!bll.ThemNganSach(dm.MaDanhMuc, (int)nudThang.Value, (int)nudNam.Value, gioiHan, out loi))
            {
                MessageBox.Show(loi, "Không thể thêm");
                return;
            }
            NapNganSach();
            LamMoiNhapNganSach();
        }

        private void btnSuaNS_Click(object sender, EventArgs e)
        {
            if (maNganSachChon == 0)
            {
                MessageBox.Show("Vui lòng chọn ngân sách cần sửa trên bảng.");
                return;
            }
            decimal gioiHan;
            if (!DocSoTien(txtGioiHan.Text, out gioiHan))
            {
                MessageBox.Show("Hạn mức không hợp lệ, vui lòng nhập số.", "Không thể sửa");
                return;
            }
            DanhMuc dm = cboDanhMucChi.SelectedItem as DanhMuc;
            if (dm == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục.", "Không thể sửa");
                return;
            }

            string loi;
            if (!bll.SuaNganSach(maNganSachChon, dm.MaDanhMuc, (int)nudThang.Value, (int)nudNam.Value, gioiHan, out loi))
            {
                MessageBox.Show(loi, "Không thể sửa");
                return;
            }
            NapNganSach();
            LamMoiNhapNganSach();
        }

        private void btnXoaNS_Click(object sender, EventArgs e)
        {
            if (maNganSachChon == 0)
            {
                MessageBox.Show("Vui lòng chọn ngân sách cần xóa trên bảng.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa ngân sách này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi;
            if (!bll.XoaNganSach(maNganSachChon, out loi))
            {
                MessageBox.Show(loi, "Không thể xóa");
                return;
            }
            NapNganSach();
            LamMoiNhapNganSach();
        }
        //----------------------tổng Quan--------------------------------------------
        private void NapTongQuan()
        {
            decimal thu = bll.TongThu();
            decimal chi = bll.TongChi();
            decimal soDu = thu - chi;

            lblTongThu.Text = thu.ToString("N0") + " ₫";
            lblTongChi.Text = chi.ToString("N0") + " ₫";
            lblSoDu.Text = soDu.ToString("N0") + " ₫";
            // Số dư âm thì chữ đỏ, còn lại xanh đậm
            lblSoDu.ForeColor = soDu < 0 ? Color.FromArgb(229, 83, 75) : Color.FromArgb(31, 122, 114);

            // 10 giao dịch mới nhất
            var ds = bll.LayGiaoDichGanDay(10)
                .Select(g => new
                {
                    Ma = g.MaGiaoDich,
                    Loai = g.LoaiGiaoDich,
                    DanhMuc = bll.TenDanhMuc(g.MaDanhMuc),
                    SoTien = g.SoTien,
                    Ngay = g.NgayGiaoDich,
                    GhiChu = g.GhiChu
                })
                .ToList();

            dgvGiaoDichGanDay.AutoGenerateColumns = true;
            dgvGiaoDichGanDay.DataSource = null;
            dgvGiaoDichGanDay.DataSource = ds;

            dgvGiaoDichGanDay.Columns["Ma"].HeaderText = "Mã";
            dgvGiaoDichGanDay.Columns["Loai"].HeaderText = "Loại";
            dgvGiaoDichGanDay.Columns["DanhMuc"].HeaderText = "Danh mục";
            dgvGiaoDichGanDay.Columns["SoTien"].HeaderText = "Số tiền";
            dgvGiaoDichGanDay.Columns["Ngay"].HeaderText = "Ngày";
            dgvGiaoDichGanDay.Columns["GhiChu"].HeaderText = "Ghi chú";
            dgvGiaoDichGanDay.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgvGiaoDichGanDay.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";

            foreach (DataGridViewRow dong in dgvGiaoDichGanDay.Rows)
            {
                bool laThu = Convert.ToString(dong.Cells["Loai"].Value) == "Thu";
                dong.Cells["SoTien"].Style.ForeColor =
                    laThu ? Color.FromArgb(46, 158, 91) : Color.FromArgb(229, 83, 75);
            }
            dgvGiaoDichGanDay.ClearSelection();
        }
        //------------------------------Thống kê----------------------------------------
        private bool KhoangNgayHopLe(DateTimePicker tu, DateTimePicker den)
        {
            if (tu.Value.Date > den.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày.", "Khoảng thời gian");
                return false;
            }
            return true;
        }
        private void KhoiTaoThongKe()
        {
            dtpThongKeTu.MaxDate = DateTime.Today;// không chọn ngày tương lai
            dtpThongKeDen.MaxDate = DateTime.Today;
            dtpThongKeTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);   // mặc định từ đầu tháng
            dtpThongKeDen.Value = DateTime.Today;
        }
        private void NapThongKe()
        {
            if (!KhoangNgayHopLe(dtpThongKeTu, dtpThongKeDen)) return;

            DateTime tu = dtpThongKeTu.Value.Date;
            DateTime den = dtpThongKeDen.Value.Date;

            decimal thu = bll.TongThu(tu, den);
            decimal chi = bll.TongChi(tu, den);
            decimal chenhLech = thu - chi;

            lblThongKeThu.Text = thu.ToString("N0") + " ₫";
            lblThongKeChi.Text = chi.ToString("N0") + " ₫";
            lblChenhLech.Text = chenhLech.ToString("N0") + " ₫";
            lblChenhLech.ForeColor = chenhLech < 0 ? Color.FromArgb(229, 83, 75) : Color.FromArgb(31, 122, 114);

            dgvTheoDanhMuc.AutoGenerateColumns = true;
            dgvTheoDanhMuc.DataSource = null;
            dgvTheoDanhMuc.DataSource = bll.ThongKeTheoDanhMuc(tu, den);

            dgvTheoDanhMuc.Columns["TenDanhMuc"].HeaderText = "Danh mục";
            dgvTheoDanhMuc.Columns["LoaiDanhMuc"].HeaderText = "Loại";
            dgvTheoDanhMuc.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvTheoDanhMuc.Columns["TongTien"].DefaultCellStyle.Format = "N0";

            foreach (DataGridViewRow dong in dgvTheoDanhMuc.Rows)
            {
                ThongKeDanhMuc tk = dong.DataBoundItem as ThongKeDanhMuc;
                if (tk != null)
                    dong.Cells["TongTien"].Style.ForeColor =tk.LoaiDanhMuc == "Thu" ? Color.FromArgb(46, 158, 91) : Color.FromArgb(229, 83, 75);
            }
            dgvTheoDanhMuc.ClearSelection();
        }

        private void btnXemThongKe_Click(object sender, EventArgs e)
        {
            NapThongKe();
        }
        //----------------------------Báo Cáo----------------------------------------
        private void KhoiTaoBaoCao()
        {
            dtpBaoCaoTu.MaxDate = DateTime.Today;
            dtpBaoCaoDen.MaxDate = DateTime.Today;
            dtpBaoCaoTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpBaoCaoDen.Value = DateTime.Today;
        }
        private void NapBaoCao()
        {
            if (!KhoangNgayHopLe(dtpBaoCaoTu, dtpBaoCaoDen)) return;

            DateTime tu = dtpBaoCaoTu.Value.Date;
            DateTime den = dtpBaoCaoDen.Value.Date;

            // --- Bảng lịch sử giao dịch trong khoảng ---
            var ds = bll.LocGiaoDich(null, null, 0, tu, den)
                .Select(g => new
                {
                    Ma = g.MaGiaoDich,
                    Ngay = g.NgayGiaoDich,
                    Loai = g.LoaiGiaoDich,
                    DanhMuc = bll.TenDanhMuc(g.MaDanhMuc),
                    SoTien = g.SoTien,
                    GhiChu = g.GhiChu
                }).ToList();

            dgvBaoCao.AutoGenerateColumns = true;
            dgvBaoCao.DataSource = null;
            dgvBaoCao.DataSource = ds;
            dgvBaoCao.Columns["Ma"].HeaderText = "Mã";
            dgvBaoCao.Columns["Ngay"].HeaderText = "Ngày";
            dgvBaoCao.Columns["Loai"].HeaderText = "Loại";
            dgvBaoCao.Columns["DanhMuc"].HeaderText = "Danh mục";
            dgvBaoCao.Columns["SoTien"].HeaderText = "Số tiền";
            dgvBaoCao.Columns["GhiChu"].HeaderText = "Ghi chú";
            dgvBaoCao.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgvBaoCao.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvBaoCao.ClearSelection();

            // --- Biểu đồ tròn: chi tiêu theo danh mục ---
            chartBaoCao.Series.Clear();
            chartBaoCao.Titles.Clear();
            chartBaoCao.Legends.Clear();
            chartBaoCao.ChartAreas.Clear();
            chartBaoCao.ChartAreas.Add(new ChartArea("vung"));
            chartBaoCao.Legends.Add(new Legend("chuThich"));

            decimal thu = bll.TongThu(tu, den);
            decimal chi = bll.TongChi(tu, den);
            chartBaoCao.Titles.Add("Thu: " + thu.ToString("N0") + "  |  Chi: " + chi.ToString("N0")
                                   + "  |  Chênh lệch: " + (thu - chi).ToString("N0"));

            Series s = new Series("Chi tiêu");
            s.ChartType = SeriesChartType.Pie;
            s.Label = "#PERCENT{P0}";
            s.LegendText = "#VALX";
            foreach (ThongKeDanhMuc tk in bll.ThongKeTheoDanhMuc(tu, den).Where(x => x.LoaiDanhMuc == "Chi"))
                s.Points.AddXY(tk.TenDanhMuc, (double)tk.TongTien);
            chartBaoCao.Series.Add(s);
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            NapBaoCao();
        }

        private void btnXuatCSV_Click(object sender, EventArgs e)
        {
            if (!KhoangNgayHopLe(dtpBaoCaoTu, dtpBaoCaoDen)) return;

            SaveFileDialog hopThoai = new SaveFileDialog();
            hopThoai.Filter = "File CSV (*.csv)|*.csv";
            hopThoai.FileName = "BaoCao_" + DateTime.Today.ToString("yyyyMMdd") + ".csv";
            if (hopThoai.ShowDialog() != DialogResult.OK) return;

            string loi;
            if (!bll.XuatBaoCaoCSV(hopThoai.FileName, dtpBaoCaoTu.Value.Date, dtpBaoCaoDen.Value.Date, out loi))
            {
                MessageBox.Show(loi, "Không thể xuất");
                return;
            }
            MessageBox.Show("Đã xuất báo cáo:\n" + hopThoai.FileName, "Thành công");
        }
        //---------------------------Sao Luu_Khoi Phuc----------------------------
        private void btnSaoLuuDuLieu_Click(object sender, EventArgs e)
        {
            dlgThuMuc.Description = "Chọn thư mục để lưu bản sao lưu";
            if (dlgThuMuc.ShowDialog() != DialogResult.OK) return;

            // Mỗi lần sao lưu tạo một thư mục con theo giờ, không ghi đè bản cũ
            string thuMuc = Path.Combine(dlgThuMuc.SelectedPath,
                                         "SaoLuu_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            string loi;
            if (!bll.SaoLuu(thuMuc, out loi))
            {
                lblTrangThai.Text = loi;
                MessageBox.Show(loi, "Sao lưu thất bại");
                return;
            }
            lblTrangThai.Text = "Đã sao lưu lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + " vào: " + thuMuc;
            MessageBox.Show("Sao lưu thành công:\n" + thuMuc, "Thành công");
        }
        private void btnKhoiPhucDuLieu_Click(object sender, EventArgs e)
        {
            dlgThuMuc.Description = "Chọn thư mục chứa 3 file sao lưu (GiaoDich.json, DanhMuc.json, NganSach.json)";
            if (dlgThuMuc.ShowDialog() != DialogResult.OK) 
                return;

            if (MessageBox.Show("Dữ liệu hiện tại sẽ được thay bằng bản sao lưu. Tiếp tục?", "Xác nhận khôi phục", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string loi;
            if (!bll.KhoiPhuc(dlgThuMuc.SelectedPath, out loi))
            {
                lblTrangThai.Text = "Khôi phục thất bại: " + loi; MessageBox.Show(loi + "\n\nDữ liệu hiện tại vẫn được giữ nguyên.", "Khôi phục thất bại");
                return;
            }

            // Dữ liệu đã đổi: làm mới các ComboBox, bảng và biến đang chọn
            NapDanhMuc();// bên trong gọi CapNhatComboDanhMuc()
            LamMoiDanhMuc();
            LamMoiNhapGiaoDich();
            LamMoiNhapNganSach();
            dangLoc = false;

            lblTrangThai.Text = "Đã khôi phục lúc " + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            MessageBox.Show("Khôi phục dữ liệu thành công.", "Thành công");
        }
    }
}
