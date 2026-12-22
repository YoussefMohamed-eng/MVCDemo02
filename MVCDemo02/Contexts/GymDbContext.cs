using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCDemo03.Entities;
using MVCDemo03.Entities.Identity;
using System.Reflection;

namespace MVCDemo03.Contexts
{
    public class GymDbContext : IdentityDbContext<ApplicationUser>
    {
        public GymDbContext(DbContextOptions<GymDbContext>options) : base(options) 
        { 

        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server = . ;Database = GymDb ; Trusted_Connection = True ; TrustServerCertificate= True");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
        #region DbSets
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Plan> Plans { get; set; }
        #endregion

        #region Identity DbSets
        //public DbSet<ApplicationUser> Users { get; set; }
        //public DbSet<IdentityRole> Rols { get; set; }
        //public DbSet<IdentityUserRole<string>> UserRoles { get; set; }

        #endregion
    }
}
