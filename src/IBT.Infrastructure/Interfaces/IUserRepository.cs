using IBT.Domain.Entities;
using IBT.Domain.Enums;

namespace IBT.Infrastructure.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task <User?> GetByEmailAsync(string email);
        Task <User?> GetByMagicLinkTokenAsync(string token);
        Task <User?> GetByRefreshTokenAsync(string refreshToken);
        Task <IEnumerable<User>> GetByRoleAsync(UserRole role);

    }
}