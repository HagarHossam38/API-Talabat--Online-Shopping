using Microsoft.AspNetCore.Mvc;
using Talabat.Core;
using Talabat.Core.Repositories.Interfaces;
using Talabat.Core.Services.Interfaces;
using Talabat.Repository;
using Talabat.Repository.Repositories;
using Talabat.Service;
using Talabat_APIs.Errors;
using Talabat_APIs.Helpers;

namespace Talabat_APIs.Extensions
{
    public static class ApplicationServicesExtensions
    {
        //Extension Method
        public static IServiceCollection  AddApplicationServices(this IServiceCollection services)
        {
            #region Allow DI for IGenericRepository

            //We can do this foreach entity
            //WebApplicationBuilder.Services.AddScoped<IGenericRepository<Product>, IGenericRepository<Product>>();
            //WebApplicationBuilder.Services.AddScoped<IGenericRepository<ProductBrand>, IGenericRepository<ProductBrand>>();
            //WebApplicationBuilder.Services.AddScoped<IGenericRepository<ProductCategory>, IGenericRepository<ProductCategory>>();

            //_______________________OR__________________________________
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            #endregion


            #region Allow DI for IUnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion


            #region Allow DI for IOrderService
            services.AddScoped<IOrderService, OrderService>();
            #endregion

            #region Allow DI for Mapper
            //WebApplicationBuilder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));
            //OR
            services.AddAutoMapper(typeof(MappingProfile)); //=> use it when you use ivalueresolver
            #endregion

            
            #region Validation Error Handling
            //Validation Error Handling
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actioncontext) =>
                {
                    //get error list
                    //Model state=> Dictionary
                    var errors = actioncontext.ModelState.Where(E => E.Value.Errors.Count() > 0)//ensure that there is an errors
                     .SelectMany(P => P.Value.Errors)
                     .Select(E => E.ErrorMessage).ToArray();
                    var ValidationErrorResponse = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };
                    //why we not used return BadRequest()=>
                    //becaue that this method will be found in classes that inherit controller base
                    //so we will use parent class
                    return new BadRequestObjectResult(ValidationErrorResponse);
                };


            });
            #endregion

            return services;
        }
    }
}
