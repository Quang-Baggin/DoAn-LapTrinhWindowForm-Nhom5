using DoAn_LapTrinhWindowForm.DAL;
using DoAn_LapTrinhWindowForm.DAL.models;
using System.Security.Cryptography;
namespace DoAn_LapTrinhWindowForm.BLL
{
    public class TemplateBLL<T> where T : class
    {
        protected readonly TemplateDAL<T> dal;
        public TemplateBLL(TemplateDAL<T> dal)
        {
            this.dal = dal;
        }
        public virtual List<T> GetList()
        {
            return dal.GetList();
        }
        public virtual T? GetById(int id)
        {
            return dal.GetById(id);
        }
        public virtual void Add(T entity)
        {
            Validate(entity);
            dal.Add(entity);
        }
        public virtual void Delete(int id)
        {
            Validate(dal.GetById(id));
            dal.Delete(id);
        }
        public virtual void Update(int id, T entity)
        {
            Validate(entity);
            dal.Update(id, entity);
        }
        public bool Exists(int id)
        {
            return dal.KiemTraTonTai(id);
        }
        protected virtual void Validate(T entity)
        {
            if (entity == null)
                throw new Exception("Dữ liệu không được để trống!");
        }
    }
}
