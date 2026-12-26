using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DoAn_LapTrinhWindowForm.DAL
{
    public class TemplateDAL<T>where T:class
    {
        private readonly Func<QLTiemNetDbContext> taoCSDL;
        public TemplateDAL(Func<QLTiemNetDbContext> taoCSDL)
        {
            this.taoCSDL = taoCSDL;
        }
        public List<T> GetList()
        {
            using (var db = taoCSDL())
            {
                return db.Set<T>().ToList();
            }

        }

        public T? GetById(int id)
        {
            using (var db = taoCSDL())
            {
                return db.Set<T>().Find(id);
            }
        }
        public void Add(T entity)
        {
            using (var db = taoCSDL())
            {
                db.Set<T>().Add(entity);
                db.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var db = taoCSDL())
            {
                T? entity = db.Set<T>().Find(id);
                if (entity != null)
                {
                    db.Set<T>().Remove(entity);
                    db.SaveChanges();
                }
                else
                {
                    throw new Exception("Không tìm thấy đối tượng để xóa.");
                }
            }
        }
        public void Update(int id, T entity)
        {
            using (var db = taoCSDL())
            {
                T? OldID = db.Set<T>().Find(id);
                if (OldID != null)
                {
                    db.Entry(OldID).CurrentValues.SetValues(entity);
                    db.SaveChanges();
                }
                else
                {
                    throw new Exception("Không tìm thấy đối tượng để cập nhật.");
                }
            }
        }

        public bool KiemTraTonTai(object id)
        {
            using var db = taoCSDL();

            return db.Set<T>().Find(id) != null;
        }
        // Lấy danh sách có điều kiện lọc và nạp kèm bảng liên quan (Include)
        // Ví dụ: GetList(p => p.TaiKhoanId == 5, "NhanVien")
        public List<T> GetList(Expression<Func<T, bool>> dieuKien, params string[] bangLienQuan)
        {
            using (var db = taoCSDL())
            {
                IQueryable<T> truyVan = db.Set<T>();
                foreach (var ten in bangLienQuan)
                    truyVan = truyVan.Include(ten);

                return truyVan.Where(dieuKien).ToList();
            }
        }

        // Sửa một bản ghi (theo id) và thêm một bản ghi ở bảng khác trong CÙNG một lần lưu
        public void SuaVaThem<TKhac>(int id, Action<T> hanhDongSua, TKhac banGhiMoi) where TKhac : class
        {
            using (var db = taoCSDL())
            {
                T? entity = db.Set<T>().Find(id);
                if (entity == null)
                    throw new Exception("Không tìm thấy đối tượng để cập nhật.");

                hanhDongSua(entity);
                db.Set<TKhac>().Add(banGhiMoi);
                db.SaveChanges();   // một lần lưu duy nhất nên hoặc cả hai cùng thành công, hoặc cả hai cùng không lưu
            }
        }
    }
}
