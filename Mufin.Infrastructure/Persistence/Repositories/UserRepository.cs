using Microsoft.EntityFrameworkCore;
using Mufin.Application.Abstractions.Persistence;
using Mufin.Domain.Entities;

namespace Mufin.Infrastructure.Persistence.Repositories
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Create(User user)
        {
            _dbContext.Set<User>().Add(user);
        }

        public async Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<User>().AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
        }

        public async Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<User>().AsNoTracking().FirstOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
        }
    }
}
