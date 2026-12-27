using DoAn_LapTrinhWindowForm.DAL;
using DoAn_LapTrinhWindowForm.DAL.models;
using DoAn_LapTrinhWindowForm.BLL.Security;

namespace DoAn_LapTrinhWindowForm.BLL
{
    // Một dòng trong bảng "Lịch sử nạp tiền" trên form
    public class LichSuNapTien
    {
        public int Id { get; set; }
        public string TenNhanVien { get; set; } = "";
        public double SoTienNap { get; set; }
    }

    public class TaiKhoanBLL : TemplateBLL<TaiKhoan>
    {
        // Các quyền hợp lệ (trùng với dữ liệu mẫu trong DataSeeder)
        public static readonly string[] DanhSachPhanQuyen = { "KhachHang", "Admin" };

        private const double TienNapToiDa = 10_000_000;

        // Dùng thêm một TemplateDAL cho bảng PhienXuLy (lịch sử nạp tiền)
        private readonly TemplateDAL<PhienXuLy> phienXuLyDAL;

        public TaiKhoanBLL() : base(new TemplateDAL<TaiKhoan>(() => new QLTiemNetDbContext()))
        {
            phienXuLyDAL = new TemplateDAL<PhienXuLy>(() => new QLTiemNetDbContext());
        }

        // ---------- Kiểm tra dữ liệu ----------
        protected override void Validate(TaiKhoan tk)
        {
            base.Validate(tk);

            if (string.IsNullOrWhiteSpace(tk.TenTaiKhoan))
                throw new Exception("Tên tài khoản không được trống!");

            if (tk.TenTaiKhoan.Length < 3 || tk.TenTaiKhoan.Length > 30)
                throw new Exception("Tên tài khoản phải từ 3 đến 30 ký tự!");

            if (tk.TenTaiKhoan.Contains(' '))
                throw new Exception("Tên tài khoản không được chứa khoảng trắng!");

            if (string.IsNullOrEmpty(tk.MatKhau) || tk.MatKhau.Length < 6)
                throw new Exception("Mật khẩu phải có ít nhất 6 ký tự!");

            if (!DanhSachPhanQuyen.Contains(tk.PhanQuyen))
                throw new Exception("Hãy chọn phân quyền cho tài khoản!");

            if (tk.SoDu < 0)
                throw new Exception("Số dư không được âm!");
        }

        // ---------- Thêm: không cho trùng tên tài khoản ----------
        public override void Add(TaiKhoan tk)
        {
            Validate(tk);

            if (GetList().Any(x =>
                x.TenTaiKhoan.Equals(
                    tk.TenTaiKhoan,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Tên tài khoản này đã tồn tại!");
            }

            tk.PasswordHash = PasswordHelper.HashPassword(tk.MatKhau);

            // Không lưu mật khẩu gốc vào cơ sở dữ liệu
            tk.MatKhau = "";

            dal.Add(tk);
        }

        // ---------- Sửa: không cho trùng tên, và KHÔNG cho sửa số dư ----------
        public override void Update(int id, TaiKhoan tk)
        {
            Validate(tk);

            var hienTai = GetById(id);
            if (hienTai == null)
                throw new Exception("Không tìm thấy tài khoản cần sửa!");

            if (GetList().Any(x => x.Id != id &&
                                   x.TenTaiKhoan.Equals(tk.TenTaiKhoan, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Tên tài khoản này đã tồn tại!");

            tk.Id = id;
            tk.SoDu = hienTai.SoDu;   // số dư chỉ thay đổi qua nạp tiền hoặc khi chơi, không sửa tay

            dal.Update(id, tk);
        }

        // ---------- Nạp tiền ----------
        public void NapTien(int taiKhoanId, int nhanVienId, double soTien)
        {
            if (taiKhoanId <= 0)
                throw new Exception("Hãy chọn tài khoản cần nạp tiền!");

            if (nhanVienId <= 0)
                throw new Exception("Hãy chọn nhân viên thực hiện!");

            if (soTien <= 0)
                throw new Exception("Số tiền nạp phải lớn hơn 0!");

            if (soTien > TienNapToiDa)
                throw new Exception($"Mỗi lần chỉ được nạp tối đa {TienNapToiDa:N0}đ!");

            var taiKhoan = GetById(taiKhoanId);
            if (taiKhoan == null)
                throw new Exception("Không tìm thấy tài khoản cần nạp tiền!");

            if (!taiKhoan.TrangThai)
                throw new Exception("Tài khoản đang bị khóa, không thể nạp tiền!");

            // Cộng số dư VÀ ghi lịch sử nạp trong CÙNG MỘT lần lưu (hàm SuaVaThem của TemplateDAL)
            dal.SuaVaThem(
                taiKhoanId,
                tk => tk.SoDu += soTien,
                new PhienXuLy
                {
                    TaiKhoanId = taiKhoanId,
                    NhanVienId = nhanVienId,
                    SoTienNap = soTien
                });
        }

        // ---------- Lịch sử nạp tiền ----------
        public List<LichSuNapTien> LayLichSuNap(int taiKhoanId)
        {
            // Lọc theo tài khoản và nạp kèm bảng NhanVien (hàm GetList có điều kiện của TemplateDAL)
            return phienXuLyDAL.GetList(p => p.TaiKhoanId == taiKhoanId, "NhanVien")
                .OrderByDescending(p => p.Id)
                .Select(p => new LichSuNapTien
                {
                    Id = p.Id,
                    TenNhanVien = p.NhanVien?.TenNhanVien ?? "",
                    SoTienNap = p.SoTienNap
                })
                .ToList();
        }

        public void ChuyenMatKhauSangHash()
        {
            var danhSach = GetList();

            foreach (var taiKhoan in danhSach)
            {
                if (!string.IsNullOrEmpty(taiKhoan.PasswordHash))
                    continue;

                if (string.IsNullOrEmpty(taiKhoan.MatKhau))
                    continue;

                taiKhoan.PasswordHash =
                    PasswordHelper.HashPassword(taiKhoan.MatKhau);

                dal.Update(taiKhoan.Id, taiKhoan);
            }
        }
        public TaiKhoan? DangNhap(string tenTaiKhoan, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenTaiKhoan) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                return null;
            }

            var taiKhoan = GetList()
                .FirstOrDefault(x =>
                    x.TenTaiKhoan.Equals(
                        tenTaiKhoan.Trim(),
                        StringComparison.OrdinalIgnoreCase));

            if (taiKhoan == null)
                return null;

            if (string.IsNullOrEmpty(taiKhoan.PasswordHash))
                return null;

            bool hopLe = PasswordHelper.VerifyPassword(
                matKhau,
                taiKhoan.PasswordHash);

            return hopLe ? taiKhoan : null;
        }
    }
}
