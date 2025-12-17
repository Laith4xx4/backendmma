using AutoMapper;
using WebApplication1.Models;
using WebApplication1.DTOs;

namespace WebApplication1.MappingProfiles
{
    public class CoachProfileMapping : Profile
    {
        public CoachProfileMapping()
        {
            // تحويل Model إلى Response DTO
            CreateMap<CoachProfile, CoachProfileResponseDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
                .ForMember(dest => dest.SessionsCount, opt => opt.MapFrom(src => src.Sessions.Count))
                .ForMember(dest => dest.FeedbacksCount, opt => opt.MapFrom(src => src.FeedbacksReceived.Count));

            // تحويل Create DTO إلى Model
            CreateMap<CreateCoachProfileDto, CoachProfile>();

            // تحويل Update DTO إلى Model
            CreateMap<UpdateCoachProfileDto, CoachProfile>();
        }
    }
}
