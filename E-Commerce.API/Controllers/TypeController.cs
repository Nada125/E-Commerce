using AutoMapper;
using E_Commerce.API.DTOs;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeController : BaseApiController
    {
        private readonly ITypeRepository _typeRepo;
        private readonly IMapper _mapper;

        public TypeController(ITypeRepository typeRepo, IMapper mapper)
        {
            _typeRepo = typeRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        {
            var types = await _typeRepo.GetAll();
            return Ok(_mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(types));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TypeDto>> GetTypeById(int id)
        {
            var type = await _typeRepo.Get(id);
            if (type == null) return NotFound();
            return Ok(_mapper.Map<ProductType, TypeDto>(type));
        }

        [HttpGet("{typeId}/products")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByTypeId(int typeId)
        {
            var products = await _typeRepo.GetProductsByTypeIdAsync(typeId);
            return Ok(_mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(products));
        }
    }
}
