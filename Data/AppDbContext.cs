using GenericRepositoryExample.Entities;
using Microsoft.EntityFrameworkCore;

namespace GenericRepositoryExample.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {
            
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Resume> Resumes { get; set; }
    }
}
