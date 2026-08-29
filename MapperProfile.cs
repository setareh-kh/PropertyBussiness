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
            CreateMap<AddPersonDto,Person>();
            CreateMap<UpdatePersonDto,Person>();
            CreateMap<AddOfficeDto,Office>();
            CreateMap<UpdateOfficeDto,Office>();
        }
    }
}