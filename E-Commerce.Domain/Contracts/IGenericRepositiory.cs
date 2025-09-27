using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        public Task<T?> Get(int Id);

        public Task<IEnumerable<T>> GetAll();

        public void Add(T item);

        public void Update(T item);

        public void Delete(T item);
    }
}
