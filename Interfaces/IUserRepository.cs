using GenericRepositoryExample.Entities;

namespace GenericRepositoryExample.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
    }
}
