using JobHubCQRS.Common.Repositories;
using JobHubCQRS.Entities.Identity;

namespace JobHubCQRS.Repositories.Interface;

public interface IUserRepository : IRepositoryQueryBase<AppUser, Guid>, IRepositoryCommandBase<AppUser, Guid>
{
    // Bạn có thể định nghĩa thêm các hàm query đặc thù cho User ở đây
    // Ví dụ: Task<AppUser?> GetUserWithRolesAsync(Guid id);
}
