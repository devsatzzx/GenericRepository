using GenericRepositoryExample.Entities;

namespace GenericRepositoryExample.Interfaces
{
    public interface IResumeRepository : IRepository<Resume>
    {
        Task<IEnumerable<Resume>> SearchBySkillAsync(string skill);
    }
}
