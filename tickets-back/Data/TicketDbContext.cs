using Microsoft.EntityFrameworkCore;

namespace tickets_back.Data
{
    public class TicketDbContext : DbContext
    {
        public TicketDbContext(DbContextOptions<TicketDbContext> options) : base(options) {}
        public DbSet<Models.Ticket> Tickets { get; set; }
    }
}
