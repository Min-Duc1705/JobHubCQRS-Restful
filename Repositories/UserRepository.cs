using JobHubCQRS.Common.Repositories;
using JobHubCQRS.Data;
using JobHubCQRS.Entities.Identity;
using JobHubCQRS.Repositories.Interface;

namespace JobHubCQRS.Repositories;

public class UserRepository : EfRepository<AppUser, Guid, JobHubDbContext>, IUserRepository
{
    public UserRepository(JobHubDbContext context) : base(context)
    {
    }

    // Implement các hàm đặc thù của IUserRepository ở đây (nếu có)
}
