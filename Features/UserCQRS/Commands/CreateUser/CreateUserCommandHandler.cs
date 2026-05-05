using AutoMapper;
using JobHubCQRS.Common.Message;
using JobHubCQRS.Common.Response;
using JobHubCQRS.Common.UnitOfWork;
using JobHubCQRS.Data;
using JobHubCQRS.Entities.Identity;
using JobHubCQRS.Features.UserCQRS.DTOs;
using JobHubCQRS.Repositories.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace JobHubCQRS.Features.UserCQRS.Commands.CreateUser;

public class CreateUserCommandHandler
    : ICommandHandler<CreateUserCommand, UserResponse>
{
    private readonly IUserRepository _userRepo;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher<AppUser> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    private const string MethodName = nameof(CreateUserCommandHandler);

    public CreateUserCommandHandler(
        IUserRepository userRepo,
        IUnitOfWork uow,
        IPasswordHasher<AppUser> passwordHasher,
        IMapper mapper,
        ILogger<CreateUserCommandHandler> logger)
    {
        _userRepo = userRepo;
        _uow = uow;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<UserResponse>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("BEGIN {MethodName} - Email: {Email}", MethodName, request.Email);

        // 1. Kiểm tra email đã tồn tại chưa
        var emailExists = await _userRepo.FindSingleAsync(u => u.Email == request.Email, cancellationToken);
        if (emailExists != null)
        {
            _logger.LogWarning("END {MethodName} - Email already exists: {Email}", MethodName, request.Email);
            return new ApiErrorResult<UserResponse>($"Email '{request.Email}' đã được sử dụng");
        }

        // 2. Tạo entity
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            FullName = $"{request.FirstName} {request.LastName}",
            Email = request.Email,
            UserName = request.Email,
            PhoneNumber = request.PhoneNumber,
        };

        // 3. Hash password
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        // 4. Lưu vào DB thông qua Repository
        _userRepo.Add(user);
        await _uow.SaveChangesAsync(cancellationToken);

        // 5. Map entity → Response DTO
        var response = _mapper.Map<UserResponse>(user);

        _logger.LogInformation("END {MethodName} - Created UserId: {UserId}", MethodName, user.Id);

        return new ApiSuccessResult<UserResponse>(response, "Tạo tài khoản thành công");
    }
}