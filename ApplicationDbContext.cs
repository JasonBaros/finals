using Microsoft.EntityFrameworkCore;
using TeamProjectApi.Models;

namespace ContempFinal
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }
        public DbSet<FavoriteBreakfast> FavoriteBreakfasts { get; set; }
        public DbSet<DreamVacation> DreamVacations { get; set; }
    }
}