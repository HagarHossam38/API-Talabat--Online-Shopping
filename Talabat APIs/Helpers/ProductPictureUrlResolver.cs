using AutoMapper;
using AutoMapper.Execution;
using Talabat.Core.Entities;
using Talabat_APIs.DTOs;

namespace Talabat_APIs.Helpers
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductToReturnDto, string>
    {
        // To accees app setting we need an oject from configuration class 

        // so we will inject object from it in the constructor
        public IConfiguration _Configuration { get; }
        public ProductPictureUrlResolver(IConfiguration configuration)
        {
            _Configuration = configuration;
        }

   

        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
        if (!string.IsNullOrEmpty(source.PictureUrl))
            {
                return $"{_Configuration["BaseUrl"]}{source.PictureUrl}";
            }
        return string.Empty;
        }
    
    }
}
