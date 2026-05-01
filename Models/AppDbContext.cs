using Microsoft.EntityFrameworkCore;

namespace CourseApi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>().HasData(
                new Course { ID = 1, Crs_name = "C# Programming", Crs_desc = "Learn basics of C#", Duration = 40 },
                new Course { ID = 2, Crs_name = "ASP.NET Core", Crs_desc = "Learn to build Web APIs", Duration = 60 }
            );
        }
    }
}
