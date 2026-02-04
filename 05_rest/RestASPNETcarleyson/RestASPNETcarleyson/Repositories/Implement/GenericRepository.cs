using Microsoft.EntityFrameworkCore;
using RestASPNETcarleyson.Model.Base;
using RestASPNETcarleyson.Model.Context;

namespace RestASPNETcarleyson.Repositories.Implement
{
    public class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly MSSQLCONTEXT _context;
        private readonly DbSet<T> _dataset;
        public GenericRepository(MSSQLCONTEXT context)
        {
            _context = context;
            _dataset = _context.Set<T>();
        }
        public List<T> FindAll()
        {
            return _dataset.ToList();
        }

        public T FindById(long id)
        {
            return _dataset.Find(id);
        }
        public T Create(T item)
        {
            _dataset.Add(item);
            _context.SaveChanges();
            return item;
        }

        public T Update(T item)
        {
            var existingItem = _dataset.Find(item.Id);
            if (existingItem == null) return null;

            _context.Entry(existingItem)
                    .CurrentValues
                    .SetValues(item);

            _context.SaveChanges();
            return existingItem;
        }

        public void Delete(long id)
        {
            var existingItem = _dataset.Find(id);
            if (existingItem == null) return;
            _dataset.Remove(existingItem);
            _context.SaveChanges();
        }

        public bool Exists(long id)
        {
            return _dataset.Any(e => e.Id == id);
        }
    }
}
