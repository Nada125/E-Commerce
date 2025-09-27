using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructures.DBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructures.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _appDbContext;

        public GenericRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<T?> Get(int Id)
        {
            if (typeof(T) == typeof(Product))
                return await _appDbContext.Set<Product>().Where(p => p.Id == Id).Include(p => p.ProductBrand).Include(p => p.ProductType).FirstOrDefaultAsync() as T;


            return await _appDbContext.Set<T>().FindAsync(Id);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            if (typeof(T) == typeof(Product))
                return (IEnumerable<T>)await _appDbContext.Set<Product>().Include(p => p.ProductBrand).Include(p => p.ProductType).ToListAsync();

            return await _appDbContext.Set<T>().ToListAsync();
        }

        public void Add(T item)
        {
            _appDbContext.Set<T>().Add(item);
            _appDbContext.SaveChanges();
        }

        public void Delete(T item)
        {
            _appDbContext.Set<T>().Remove(item);
            _appDbContext.SaveChanges();
        }


        public void Update(T item)
        {
            _appDbContext.Set<T>().Update(item);
            _appDbContext.SaveChanges();
        }
    }
}
