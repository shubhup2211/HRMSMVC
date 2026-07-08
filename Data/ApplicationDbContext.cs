using HRMSMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace HRMSMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EventType> EventTypes { get; set; }
        public DbSet<EventList> EventLists { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainingType> TrainingTypes { get; set; }
        public DbSet<Training> Trainings { get; set; }

    }
}
