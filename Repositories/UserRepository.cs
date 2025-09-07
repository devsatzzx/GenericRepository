using GenericRepositoryExample.Data;
using GenericRepositoryExample.Entities;
using GenericRepositoryExample.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GenericRepositoryExample.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        /// <summary>
        /// UserRepository extends BaseRepository and adds user-specific queries.
        /// </summary>
        public UserRepository(AppDbContext context):base(context)
        {
            // Calls the constructor of BaseRepository to set _context and _dbSet
        }

        /// <summary>
        /// Finds a user by email. Uses FirstOrDefaultAsync which returns null if not found.
        /// </summary>
        public async Task<User?> GetByEmailAsync(string email)
        {
            // _dbSet is protected in BaseRepository, so we can access it here
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
