using AutoMapper;
using Talabat.Core.Entities;
using UserAddress=Talabat.Core.Entities.Identity.Address;
using OrderAddress= Talabat.Core.Entities.Order.Address;
using Talabat_APIs.DTOs;

namespace Talabat_APIs.Helpers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // CreateMap<Product, ProductToReturnDto>();
            //it will map Product Attributes to ProductToReturnDto Attributes
            //if its have the same attribute name and data typer
            //if not?
            // we need to map it manullay

            CreateMap<Product, ProductToReturnDto>()
                .ForMember(P => P.Brand, O => O.MapFrom(B => B.Name))
                .ForMember(P => P.Category, O => O.MapFrom(C => C.Name))
               // .ForMember(P=>P.PictureUrl,Pic=>Pic.MapFrom(U=>$"{BaseUrl}{U.PictureUrl}"));
               //We will use another override to mapfrom
               .ForMember(P => P.PictureUrl, Pic => Pic.MapFrom<ProductPictureUrlResolver>());



            //------------------

            CreateMap<UserAddress, AddressDto>().ReverseMap();
            CreateMap<OrderAddress, AddressDto>().ReverseMap()
                .ForMember(O=>O.FirstName,A=>A.MapFrom(A=>A.FName))
                .ForMember(O=>O.LastName, A=>A.MapFrom(A=>A.LName) );
        }
    }
}
