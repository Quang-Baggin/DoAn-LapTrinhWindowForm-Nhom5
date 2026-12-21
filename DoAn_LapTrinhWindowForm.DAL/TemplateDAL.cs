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
    }
}
