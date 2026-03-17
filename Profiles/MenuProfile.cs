using AutoMapper;
using Microsoft.Identity.Client;
using RestorantApi.DTOs.MenuDtos;
using RestorantApi.Modules;

namespace RestorantApi.Profiles
{
    public class MenuProfile : Profile
    {
        public MenuProfile()
        {
            CreateMap<Menu, MenuResponseDto>();
            CreateMap<MenuUpdateDto, Menu>();
            CreateMap<MenuCreateDto, Menu>();
        }
    }
}