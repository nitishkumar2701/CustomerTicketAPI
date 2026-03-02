using CustomerTicketAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerTicketAPI.DatabaseConnection
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CustSupportTicket> CustSupportTickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CustSupportTicket>()
                .ToTable("CustSupportTickets", schema: "dbo")
                .HasKey(t => t.TicketId);

        }
    }
}