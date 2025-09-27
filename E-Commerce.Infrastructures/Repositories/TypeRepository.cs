using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using E_Commerce.Infrastructures.DBContext;

namespace E_Commerce.Infrastructures.Repositories
{
    public class TypeRepository : GenericRepository<ProductType>, ITypeRepository
    {
        private readonly AppDbContext _appDbcontext;

        public TypeRepository(AppDbContext appDbcontext) : base(appDbcontext)
        {
            _appDbcontext = appDbcontext;
        }
        public async Task<List<Product>> GetProductsByTypeIdAsync(int typeId)
        {
            return await _appDbcontext.Products
                .Include(p => p.ProductBrand)
                         .Include(p => p.ProductType)
                                 .Where(p => p.ProductTypeId == typeId)
                                 .ToListAsync();
        }
    }

}
