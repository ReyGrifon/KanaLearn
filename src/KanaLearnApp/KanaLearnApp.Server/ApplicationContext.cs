using KanaLearnApp.Server.Domain;
using Microsoft.EntityFrameworkCore;

namespace KanaLearnApp.Server
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Kana> Kana { get; set; }
        public DbSet<UserKanaStatistic> KanaStatistic { get; set; }
        public ApplicationContext()
        {

        }
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=KanaLearn.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kana>()
                .HasData(KanaData.GetKana());
        }
    }
}