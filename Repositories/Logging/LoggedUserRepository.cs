using GenericRepositoryExample.Entities;
using GenericRepositoryExample.Interfaces;

namespace GenericRepositoryExample.Repositories.Logging
{
    /// <summary>
    /// Logs method calls and delegates real work to inner IUserRepository.
    /// </summary>
    public class LoggedUserRepository : IUserRepository
    {
        private readonly IUserRepository _inner;
        private readonly ILogger<LoggedUserRepository> _logger;
        public LoggedUserRepository(IUserRepository inner, ILogger<LoggedUserRepository> logger)
        {
            _inner = inner;
            _logger = logger;
        }
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all users...");
            return await _inner.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching user by id: {id}");
            return await _inner.GetByIdAsync(id);
        }

        public async Task AddAsync(User entity)
        {
            _logger.LogInformation($"Adding user with email: {entity.Email}");
            await _inner.AddAsync(entity);
        }

        public async Task UpdateAsync(User entity)
        {
            _logger.LogInformation($"Updating user with id: {entity.Id}");
            await _inner.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation($"Deleting user with id: {id}");
            await _inner.DeleteAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            _logger.LogInformation($"Fetching user by email: {email}");
            return await _inner.GetByEmailAsync(email);
        }
    }
}
