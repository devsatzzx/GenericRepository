using GenericRepositoryExample.Data;
using GenericRepositoryExample.Entities;
using GenericRepositoryExample.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GenericRepositoryExample.Repositories
{
    /// <summary>
    /// ResumeRepository handles resume-specific queries.
    /// </summary>
    public class ResumeRepository : BaseRepository<Resume>, IResumeRepository
    {
        public ResumeRepository(AppDbContext context) : base(context) { }

        /// <summary>
        /// Search resumes by keyword in skillset (case-insensitive).
        /// </summary>
        public async Task<IEnumerable<Resume>> SearchBySkillAsync(string skill)
        {
            return await _dbSet
                .Where(r => r.Skills.Contains(skill))
                .ToListAsync();
        }
    }
}
