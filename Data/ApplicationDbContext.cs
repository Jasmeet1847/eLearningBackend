using Microsoft.EntityFrameworkCore;
using Backend.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Backend.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        protected readonly IConfiguration Configuration;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Don't configure if options were passed in constructor
            if (!optionsBuilder.IsConfigured)
            {
                // Connect to SQL Server with connection string from app settings
                optionsBuilder.UseSqlServer(Configuration.GetConnectionString("GotoStoreDB"));
            }
        }

        // DbSet properties for your entities
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> DemoStudents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the one-to-many relationship between Teacher and DemoStudent
            modelBuilder.Entity<Student>()
                .HasOne(ds => ds.Teacher)
                .WithMany(t => t.Students)
                .HasForeignKey(ds => ds.TeacherId);

            // You can add more configurations if necessary
        }
    }
}
