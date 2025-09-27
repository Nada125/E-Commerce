using AutoMapper;
using E_Commerce.API.DTOs;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : BaseApiController
    {
        private readonly IBrandRepository _brandRepo;
        private readonly IMapper _mapper;

        public BrandController(IBrandRepository brandRepo, IMapper mapper)
        {
            _brandRepo = brandRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
        {
            var brands = await _brandRepo.GetAll();
            return Ok(_mapper.Map<IEnumerable<Brand>, IEnumerable<BrandDto>>(brands));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BrandDto>> GetBrandById(int id)
        {
            var brand = await _brandRepo.Get(id);
            if (brand == null) return NotFound();
            return Ok(_mapper.Map<Brand, BrandDto>(brand));
        }

        [HttpGet("{brandId}/products")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByBrandId(int brandId)
        {
            var products = await _brandRepo.GetProductsByBrandIdAsync(brandId);
            return Ok(_mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(products));
        }
    }
}
