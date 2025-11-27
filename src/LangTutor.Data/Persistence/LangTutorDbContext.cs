using LangTutor.Data.Persistence.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LangTutor.Data.Persistence
{
    public class LangTutorDbContext : IdentityDbContext
    {
        public LangTutorDbContext(DbContextOptions<LangTutorDbContext> options) : base(options)
        {
        }

        public DbSet<Homeworks> Homeworks { get; set; }
        public DbSet<Submissions> Submissions { get; set; }
        public DbSet<Materials> Materials { get; set; }
        public DbSet<LessonEvents> LessonEvents { get; set; }
        public DbSet<DictionaryEntries> DictionaryEntries { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<TeacherProfile> TeacherProfiles { get; set; }
        public DbSet<TeacherStudentLink> TeacherStudentLinks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<TeacherStudentLink>()
                .HasKey(tsl => new { tsl.TeacherId, tsl.StudentId });
        }
    }
}
