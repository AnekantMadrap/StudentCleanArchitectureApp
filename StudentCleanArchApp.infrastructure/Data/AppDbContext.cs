using Microsoft.EntityFrameworkCore;
using StudentCleanArchApp.core.Entities;

namespace StudentCleanArchApp.infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<StudentEntity> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentEntity>().ToTable("StudentMasterTbl");
        }
    }
}
