
using ProgressHub.Models;
using Microsoft.EntityFrameworkCore;



namespace ProgressHub.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Achiever> Achievers { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<Visitor> visitors { get; set; }

        // public DbSet<SystemUser> Users { get; set; }
        // public DbSet<Recurrence> Recurrences { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Achiever>()
                .HasOne(a => a.Person)
                .WithOne(p => p.Achiever)
                .HasForeignKey<Achiever>(a => a.PersonId);

            base.OnModelCreating(modelBuilder);

        }


    }


}
