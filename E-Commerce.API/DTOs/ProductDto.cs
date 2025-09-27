using E_Commerce.Domain.Entities;
using ProductType = E_Commerce.Domain.Entities.ProductType;

namespace E_Commerce.API.DTOs
{
    public class ProductDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        public int ProductTypeId { get; set; }
        public string ProductType { get; set; } = null!;
        public int ProductBrandId { get; set; }
        public string ProductBrand { get; set; }
    }
}
