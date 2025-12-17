using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;

public class MemberProfileAutoMapper : Profile
{
    public MemberProfileAutoMapper()
    {
        CreateMap<MemberProfile, MemberProfileResponseDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
            .ForMember(dest => dest.BookingsCount, opt => opt.MapFrom(src => src.Bookings.Count))
            .ForMember(dest => dest.AttendanceCount, opt => opt.MapFrom(src => src.Attendances.Count))
            .ForMember(dest => dest.FeedbacksGivenCount, opt => opt.MapFrom(src => src.FeedbacksGiven.Count))
            .ForMember(dest => dest.ProgressRecordsCount, opt => opt.MapFrom(src => src.ProgressRecords.Count));

        CreateMap<CreateMemberProfileDto, MemberProfile>();
        CreateMap<UpdateMemberProfileDto, MemberProfile>();
    }
}
