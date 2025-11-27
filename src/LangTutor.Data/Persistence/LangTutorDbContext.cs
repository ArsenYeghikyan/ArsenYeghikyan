using LangTutor.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace LangTutor.Data.Persistence
{
    public class LangTutorDbContext : DbContext
    {
        public LangTutorDbContext(DbContextOptions<LangTutorDbContext> options) : base(options)
        {
        }

        public DbSet<Homework> Homeworks { get; set; }
    }
}
