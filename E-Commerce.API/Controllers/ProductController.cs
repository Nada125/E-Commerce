using AutoMapper;
using E_Commerce.API.DTOs;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseApiController
    {
        
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }



        [HttpGet("{Id}")]
        public async Task<ActionResult<ProductDto>> Get(int Id)
        {

            var productRepo = _unitOfWork.Repository<Product>();

            var product = await productRepo.Get(Id);

            if (product == null)
                return NotFound();


            return Ok(_mapper.Map<Product, ProductDto>(product));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            

            var ProductRepo = _unitOfWork.Repository<Product>();

            var products = ProductRepo.GetAll();

            return Ok(_mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(await products));
        }

    }
}
