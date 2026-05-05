using AutoMapper;
using JobHubCQRS.Common.Mappings;
using JobHubCQRS.Common.Message;
using JobHubCQRS.Features.UserCQRS.DTOs;

namespace JobHubCQRS.Features.UserCQRS.Commands.CreateUser;

// IMapFrom<CreateUserDTO>: AutoMapper tự động map DTO → Command ở Controller
public class CreateUserCommand : ICommand<UserResponse>, IMapFrom<CreateUserDTO>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public void Mapping(Profile profile)
    {
        // Map thẳng vì tên property giống nhau
        profile.CreateMap<CreateUserDTO, CreateUserCommand>();
    }
}