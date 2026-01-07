using AutoMapper;
using BusinessCardAPI.Dto;
using BusinessCardAPI.Models;

namespace BusinessCardAPI.Services.Settings
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<AppUserDto, AppUser>().ReverseMap();
            });
            return mappingConfig;
        }
    }

}