using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.ProductDtos;
using WebApplication1.Entities;
using WebApplication1.Filters;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // This MVC-only filter handles controller exception; middleware remains the fallback outside MVC
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public class ProductsController : ControllerBase
    {

        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<ProductsController> _logger;
        private readonly IMapper _mapper;

        public ProductsController(ApplicationDbContext dbContext, ILogger<ProductsController> logger, IMapper mapper)
        {
            //_dbContext = new ApplicationDbContext();
            _dbContext = dbContext;
            _logger = logger;
            _mapper = mapper;
        }

        // CRUD (Create, Get All, Get By ID, Update, Delete)
        [HttpGet("GetAllProducts")]
        // Opt in on this endpoint to demonstrate the synchronus before/after logging hooks.
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _dbContext.Products.ToListAsync();

            //List<GetProductResponse> getProducts = new();
            //foreach (var product in products)
            //{
            //    var productResponse = new GetProductResponse
            //    {
            //        Id = product.Id,
            //        Price = product.Price,
            //        ProductName = product.Name,
            //        CategoryId = product.CategoryId,
            //        CategoryName = product?.Category?.Name ?? string.Empty
            //    };

            //    getProducts.Add(productResponse);
            //}
            //foreach (var product in products)
            //{
            //    var response = _mapper.Map<GetProductResponse>(product);

            //    getProducts.Add(response);
            //}

            var getProducts = _mapper.Map<List<GetProductResponse>>(products);
            return Ok(products);
        }

        [HttpGet]
        [Route("GetById/{id:int}")]
        // This endpoint demonstrates wrapping the asynchronous action delegate to mease duration.
        [ServiceFilter(typeof(ActionTimingFilter))]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product is null)
            {
                _logger.LogWarning($"Product with ID = {id} is not found.");
                return NotFound($"Product with ID = {id} is not found.");
            }

            //var response = new GetProductResponse
            //{
            //    Id = product.Id,
            //    Price = product.Price,
            //   ProductName = product.Name,
            //   CategoryId = product.CategoryId,
            //   CategoryName = product?.Category?.Name ?? string.Empty
            //};

            var response = _mapper.Map<GetProductResponse>(product);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price,
                CategoryId = request.CategoryId
            };

            await _dbContext.Products.AddAsync(product);
            await _dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductRequest request)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == request.Id);

            if (product is null)
                return NotFound();

            product.Name = request.Name;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;

            _dbContext.Products.Update(product);
            await _dbContext.SaveChangesAsync();
            return Ok(product);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product is null)
                return NotFound();

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();

            return Ok("Product Deleted Successfully!");
        }
        //[HttpDelete]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);

        //    if (product is null)
        //        return NotFound();

        //    //_dbContext.Products.Remove(product);
        //    product.IsDeleted = true;

        //    _dbContext.Products.Update(product);
        //    await _dbContext.SaveChangesAsync();

        //    return Ok("Product Deleted Successfully!");
        //}
    }
}
