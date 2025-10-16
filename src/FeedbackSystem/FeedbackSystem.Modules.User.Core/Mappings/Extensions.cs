using AutoMapper;
using FeedbackSystem.Modules.User.Core.DTO;
using FeedbackSystem.Modules.User.Core.Models;

namespace FeedbackSystem.Modules.User.Core.Mappings
{
    public static class Extensions
    {
        private static IMapper _mapper;

        static Extensions()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<AppUser, AppUserDto>();
                config.CreateMap<AppUserDto, AppUser>();
            });
            _mapper = mappingConfig.CreateMapper();
        }

        public static AppUserDto AsDto(this AppUser feedback)
        {
            return _mapper.Map<AppUserDto>(feedback);
        }

        public static AppUser AsModel(this AppUserDto feedbackDto)
        {
            return _mapper.Map<AppUser>(feedbackDto);
        }
    }
}