using Mufin.Domain.Entities;

namespace Mufin.Application.Abstractions.Persistence
{
    public interface IUserRepository
    {
        void Create(User user);
        Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken);
        Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken);
    }
}
