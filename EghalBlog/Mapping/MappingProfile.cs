using AutoMapper;
using EghalBlog.DTO.CategoryDTOs;
using EghalBlog.DTO.PostDTOs;
using EghalBlog.DTO.UserDTOs;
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

            CreateMap<CategoryDTO, Category>().ReverseMap();
            CreateMap<CategoryResponseDTO, Category>().ReverseMap();

            CreateMap<PostDTO, Post>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<Post, PostResponseDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
        }
    }
}
