using GenericRepositoryExample.Data;
using GenericRepositoryExample.Entities;
using GenericRepositoryExample.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GenericRepositoryExample.Repositories
{
    /// <summary>
    /// BlogRepository handles blog-specific queries.
    /// </summary>
    public class BlogRepository : BaseRepository<Blog>, IBlogRepository
    {
        public BlogRepository(AppDbContext context) : base(context) { }

        /// <summary>
        /// Returns all blogs written by a specific author.
        /// </summary>
        public async Task<IEnumerable<Blog>> GetBlogsByAuthorIdAsync(int authorId)
        {
            return await _dbSet
                .Where(b => b.AuthorId == authorId)
                .ToListAsync();
        }

    }
}
