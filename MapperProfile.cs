using AutoMapper;
using PropertyBusiness.Dtos;
using PropertyBusiness.Models;
namespace PropertyBusiness
{
        public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            //mapping requestDtos to models
            CreateMap<CreatePersonDto,Person>().ForMember(dest => dest.Id , opt => opt.Ignore());
            CreateMap<UpdatePersonDto,Person>();
            CreateMap<AddOfficeDto,Office>();
            CreateMap<UpdateOfficeDto,Office>();
            
        }
    }
}