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
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        private readonly AppDbContext _appDbcontext;

        public BrandRepository(AppDbContext appDbcontext) : base(appDbcontext)
        {
            _appDbcontext = appDbcontext;
        }
        public async Task<List<Product>> GetProductsByBrandIdAsync(int brandId)
        {
            return await _appDbcontext.Products
                .Include(p => p.ProductBrand)
                         .Include(p => p.ProductType)
                                 .Where(p => p.ProductBrandId == brandId)
                                 .ToListAsync();
        }
    }

}
