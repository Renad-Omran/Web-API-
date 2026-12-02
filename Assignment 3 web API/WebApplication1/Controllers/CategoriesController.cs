    using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using WebApplication1.Data;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Dtos.ProductDtos;
using WebApplication1.Entities;
using WebApplication1.Repositories;
using WebApplication1.Results;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController(ICategoryService service, ILogger<CategoriesController> logger, IMapper mapper) : ControllerBase
    //public class CategoriesController(ICategoryRepository repository, ILogger<CategoriesController> logger, IMapper mapper) : ControllerBase
    //public class CategoriesController(ApplicationDbContext dbContext, ILogger<CategoriesController> logger, IMapper mapper) : ControllerBase
    {
        //private readonly ApplicationDbContext _dbContext;
        //private readonly ILogger<CategoriesController> _logger;
        //private readonly IMapper _mapper;

        //public CategoriesController(ApplicationDbContext dbContext, ILogger<CategoriesController> logger, IMapper mapper)
        //{
        //    _dbContext = dbContext;
        //    _logger = logger;
        //    _mapper = mapper;
        //}


        #region Pagaination and Generic Result

        //[HttpGet]
        //public async Task<IActionResult> GetAll(int pageNumber, int PageSize, string? searchTerm)
        //{
        //    List<Category> categories;
        //    var totalCount = 0;
        //    if (searchTerm is not null)
        //    {
        //        categories = dbContext.Set<Category>()
        //            .Where(c => c.Name.Contains(searchTerm))
        //            .Skip((pageNumber - 1) * PageSize)
        //            .Take(PageSize)
        //            .ToList();

        //        totalCount = await dbContext.Categories.CountAsync(p => p.Name.Contains(searchTerm));
        //    }
        //    else
        //    {
        //        categories = dbContext.Set<Category>()
        //            .Skip((pageNumber - 1) * PageSize)
        //            .Take(PageSize)
        //            .ToList();
        //        totalCount = await dbContext.Categories.CountAsync();
        //    }


        //    logger.LogInformation("Get All Categories Endpoint", categories);

        //    var categoriesResponse = mapper.Map<List<Category>, List<GetCategoryReponse>>(categories);
        //    var paginatedList = new PaginatedList<GetCategoryReponse>()
        //    {
        //        PageSize = PageSize,
        //        PageNumber = pageNumber,
        //        TotalRecords = totalCount,
        //        TotalPage = (int)Math.Ceiling(totalCount / ((double)pageNumber * PageSize)),
        //        Data = categoriesResponse
        //    };

        //    var result = GenericResult<PaginatedList<GetCategoryReponse>>.Success(paginatedList);

        //    return Ok(result);
        //} 
        #endregion

        #region Category Repository
        //[HttpGet("GetAllWithCriteria")]
        //public async Task<IActionResult> GetAllWithCriteria(int pageNumber, int PageSize, string? searchTerm)
        //{
        //    var categoryPaginatedList = await repository.GetAllAsync(pageNumber, PageSize, searchTerm);
        //    var response = MapFromEntitiesToDtos(categoryPaginatedList);

        //    var result = GenericResult<PaginatedList<GetCategoryReponse>?>.Success(response);
        //    return Ok(result);
        //}

        //[HttpGet("GetAll")]
        //public async Task<IActionResult> GetAll()
        //{
        //    var entities = await repository.GetAllAsync();

        //    var response = mapper.Map<IEnumerable<Category>?, IEnumerable<GetCategoryReponse>>(entities);
        //    var result = GenericResult<IEnumerable<GetCategoryReponse>>.Success(response);

        //    return Ok(result);
        //}

        //private PaginatedList<GetCategoryReponse> MapFromEntitiesToDtos(PaginatedList<Category>? list)
        //{
        //    var categoriesResponse = mapper.Map<IEnumerable<Category>?, IEnumerable<GetCategoryReponse>>(list.Data);
        //    return new PaginatedList<GetCategoryReponse>
        //    {
        //        Data = categoriesResponse,
        //        PageNumber = list.PageNumber,
        //        PageSize = list.PageSize,
        //        TotalPage = list.TotalPage,
        //        TotalRecords = list.TotalRecords
        //    };
        //} 
        #endregion


        #region Service
        /// <summary>
        /// Retrieves a category by its identifier.
        /// </summary>
        /// <remarks>
        /// The identifier is supplied as a query parameter. Example: <c>GET /api/Categories?id=1</c>.
        /// </remarks>
        /// <param name="id">The unique identifier of the category to retrieve.</param>
        /// <response code="200">The category was found. The response value contains the category details.</response>
        /// <response code="404">No category exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred. The response uses the Problem Details format.</response>
        [HttpGet]
        [ProducesResponseType(typeof(GenericResult<GetCategoryReponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GenericResult<GetCategoryReponse>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromQuery] int id)
        {
            //throw new NotImplementedException();
            var result = await service.GetByIdAsync(id);
           return (result.IsSuccess) ? Ok(result) : NotFound(result);
        }
        #endregion
    }
}
