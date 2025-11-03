using Microsoft.EntityFrameworkCore;
using Andrii.wwwroot.Models;
using Andrii.Models; // Простір імен, де знаходяться твої моделі

namespace Andrii.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Таблиці з БД
        public DbSet<Doctor> Doctor { get; set; }
        public DbSet<Visit> Visits { get; set; }
        // Якщо будуть інші таблиці:
        // public DbSet<Patient> Patients { get; set; }
        // public DbSet<Room> Rooms { get; set; }
    }
}
