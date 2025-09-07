using GenericRepositoryExample.Entities;

namespace GenericRepositoryExample.Interfaces
{
    public interface IBlogRepository:IRepository<Blog>
    {
        Task<IEnumerable<Blog>> GetBlogsByAuthorIdAsync(int authorId);
    }
}
