using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.Products_Specs;
using Talabat.Core.Repositories.Interfaces;
using Talabat.Core.Specifications;
using Talabat.Core.Specifications.Products_Specs;
using Talabat_APIs.DTOs;
using Talabat_APIs.Errors;
using Talabat_APIs.Helpers;

namespace Talabat_APIs.Controllers
{
    [Route("api/[controller]")] //must added to define that is in api controller
    [ApiController]
    public class ProductsController : BaseAPIController
    {

        public IGenericRepository<Product> _ProductRepo { get; }
        public IGenericRepository<ProductBrand> _brandsRepo { get; }
        public IGenericRepository<ProductCategory> _categoriesRepo { get; }
        public IMapper _Mapper { get; }
        public ProductsController(IGenericRepository<Product> ProductRepo,
            IGenericRepository<ProductBrand> brandsRepo,
            IGenericRepository<ProductCategory> categoriesRepo,
            IMapper mapper)
        {
            _ProductRepo = ProductRepo; //We need to Allow DI
            _brandsRepo = brandsRepo;
            _categoriesRepo = categoriesRepo;
            _Mapper = mapper;
        }


        //2 Endpoint (zai el action)


        //[Authorize(AuthenticationSchemes ="Bearer")]//Determine which schema you will use
        [Authorize]//We changes default schema in Program.cs so we don't need to detrmine it here
        [HttpGet]
        //Route => api/Products
        //Verb Get
        // public async Task<IActionResult> GetProducts() lazm n7dd el return type
        //public async Task<IEnumerable<Product>> GetProducts() //bs kda msh h3rf ast5dm Ok fn

        [ProducesResponseType(typeof(IReadOnlyList<ProductToReturnDto>), StatusCodes.Status200OK)]
  
        public async Task<ActionResult<IReadOnlyList< ProductToReturnDto>>> GetProducts(
          [FromQuery]ProductSpecParams productSpec)
            //nullable? it's not mandatory to filter or sort the products
        
        {
            #region After Specification Design Pattern

           //var  Spec= new BaseSpecifications<Product>();//includes list is empty=> so will not work
          //For Sorting
            var  Spec= new ProductWithBrandAndCategorySpecifications(productSpec);

            // For Filtration by brand or Category
            //includes list is empty=> so will not work
            var products = await _ProductRepo.GetAllWithSpecAsync(Spec);

            //another Query (another Request to DB)
            var countSpec= new ProductWithCountSpecifications(productSpec);
            var count=await _ProductRepo.GetCountAsync(countSpec);
            #endregion

            #region Before Specification Design Pattern
            /*  var products = await _ProductRepo.GetAllAsync();*/

            ////json not return all details we needed 
            //JsonResult result = new JsonResult(products);

            //OkObjectResult result = new OkObjectResult(products);
            //result.ContentTypes = new Microsoft.AspNetCore.Mvc.Formatters.MediaTypeCollection();
            //result.StatusCode = 200;
            //result.Formatters


            // We have built in function 
            // OK(products) 

            #endregion


            var result=_Mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(products);
            return Ok(new Pagination<ProductToReturnDto>(productSpec.PageIndex, productSpec.PageSize, count, result) );
        }



//-----------------------------------------------------------------------------------

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductToReturnDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductToReturnDto>> GetProductById(int id){



            #region  Before Specification Design Pattern
           //  var product = await _ProductRepo.GetAsync(id);
            #endregion

            #region  After Specification Design Pattern
            var Spec = new ProductWithBrandAndCategorySpecifications(id);
            var product = await _ProductRepo.GetWithSpecAsync(Spec);
            #endregion

            if (product is null) {

                //return NotFound();
               // return NotFound(new {Message="Not Found :(", StatusCode=404});//lw 3aizen n8ir shakl el output 
                return NotFound(new ApiResponse(404, "Not Found :("));//lw 3aizen n8ir shakl el output 
            }
            var result = _Mapper.Map<Product, ProductToReturnDto>(product);
            return Ok(result);
           
            }


        [HttpGet("brands")]//Get: /api/Products/brands
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetBrands()
        {
            var brands= await _brandsRepo.GetAllAsync();
            return Ok(brands);


        }
        [HttpGet("categories")]//Get: /api/Products/categories
        public async Task<ActionResult<IReadOnlyList<ProductCategory>>> GetCategories()
        {
            var categories= await _categoriesRepo.GetAllAsync();
            return Ok(categories);
        }

    }
}
