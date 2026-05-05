using AutoMapper;
using JobHubCQRS.Common.Mappings;
using JobHubCQRS.Entities.Identity;

namespace JobHubCQRS.Features.UserCQRS.DTOs;

public class UserResponse : IMapFrom<AppUser>
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedDate { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<AppUser, UserResponse>()
            .ForMember(d => d.FullName,
                opt => opt.MapFrom(s => $"{s.FirstName} {s.LastName}".Trim()));
    }
}
