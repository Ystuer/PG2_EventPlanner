using EventPlanner.Persistence.Model;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Persistence
{
    public class EventPlannerDbContext: DbContext
    {
        public DbSet<Locatie> Locaties { get; set; }
        public DbSet<Evenement> Evenementen { get; set; }
        public DbSet<Taak> Taken { get; set; }

        private readonly string ConnectionString = "server=127.0.0.1;port=3306;database=eventplanner;user=root;password=root";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(ConnectionString, new MySqlServerVersion(ServerVersion.AutoDetect(ConnectionString)));
        }

        public EventPlannerDbContext(DbContextOptions<EventPlannerDbContext> options) : base(options) { }
    }
}
