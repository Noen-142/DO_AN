using Quan_Ly_Chi_Tieu.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Quan_Ly_Chi_Tieu.DAL
{
    public class LuuTruJSON
    {
        private static readonly JsonSerializerOptions Opt =
            new JsonSerializerOptions { WriteIndented = true };

        // Thư mục Data nằm cạnh file .exe
        public static readonly string ThuMucData =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        public const string FileGiaoDich = "GiaoDich.json";
        public const string FileDanhMuc = "DanhMuc.json";
        public const string FileNganSach = "NganSach.json";

        private static List<T> Doc<T>(string thuMuc, string tenFile)
        {
            string duongDan = Path.Combine(thuMuc, tenFile);
            if (!File.Exists(duongDan)) return new List<T>();

            string json = File.ReadAllText(duongDan);
            if (string.IsNullOrWhiteSpace(json)) return new List<T>();

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
        public DuLieuUngDung DocTatCa()
        {
            return DocTuThuMuc(ThuMucData);
        }
        public DuLieuUngDung DocTuThuMuc(string thuMuc)
        {
            return new DuLieuUngDung
            {
                DSGiaoDich = Doc<GiaoDich>(thuMuc, FileGiaoDich),
                DSDanhMuc = Doc<DanhMuc>(thuMuc, FileDanhMuc),
                DSNganSach = Doc<NganSach>(thuMuc, FileNganSach)
            };
        }
        private static void Ghi<T>(string thuMuc, string tenFile, List<T> ds)
        {
            Directory.CreateDirectory(thuMuc);
            File.WriteAllText(Path.Combine(thuMuc, tenFile),
                              JsonSerializer.Serialize(ds, Opt));
        }

        public void GhiTatCa(DuLieuUngDung data)
        {
            Ghi(ThuMucData, FileGiaoDich, data.DSGiaoDich);
            Ghi(ThuMucData, FileDanhMuc, data.DSDanhMuc);
            Ghi(ThuMucData, FileNganSach, data.DSNganSach);
        }
        public void SaoLuu(string thuMucDich)
        {
            Directory.CreateDirectory(thuMucDich);
            foreach (string ten in new[] { FileGiaoDich, FileDanhMuc, FileNganSach })
            {
                string nguon = Path.Combine(ThuMucData, ten);
                if (File.Exists(nguon))
                    File.Copy(nguon, Path.Combine(thuMucDich, ten), true);
            }
        }
    }

}
