using Microsoft.EntityFrameworkCore;

namespace ZooProject.Models
{
    public class ZooDbContext : DbContext
    {
        public ZooDbContext(DbContextOptions<ZooDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TicketType).HasMaxLength(100);
                entity.Property(e => e.VisitorName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.VisitorEmail).IsRequired().HasMaxLength(200);
                entity.Property(e => e.VisitorPhone).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CardNumber).HasMaxLength(50);
                entity.Property(e => e.CardExpiry).HasMaxLength(10);
                entity.Property(e => e.CardCvv).HasMaxLength(10);
                entity.Property(e => e.TotalPrice).HasPrecision(18, 2);

                entity.Property(e => e.ExcursionDate)
                    .HasColumnType("timestamp without time zone");

                entity.HasIndex(e => e.VisitorEmail);
                entity.HasIndex(e => e.ExcursionDate);
            });
        }
    }
}