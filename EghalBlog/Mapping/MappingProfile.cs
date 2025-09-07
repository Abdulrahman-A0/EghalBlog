using AutoMapper;
using EghalBlog.DTO;
using EghalBlog.Models;

namespace EghalBlog.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UserRegisterDTO, User>()
                .ForMember(dest => dest.UserName, src => src.MapFrom(src => src.Email))
                .ReverseMap();
            CreateMap<UserEditDTO, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ReverseMap();
        }
    }
}
