using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructures.DBContext;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructures.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _appDbContext;

        Hashtable repositories;
        public UnitOfWork(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            repositories = new Hashtable();
        }
        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var key = typeof(T).Name;

            if (!repositories.ContainsKey(key))
            {
                repositories.Add(key, new GenericRepository<T>(_appDbContext));
            }

            return repositories[key] as IGenericRepository<T>;

        }


        public int Complete()
        {
            return _appDbContext.SaveChanges();
        }


        public void Dispose()
        {
            _appDbContext.Dispose();
        }

    }
}
