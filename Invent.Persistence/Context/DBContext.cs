using Microsoft.EntityFrameworkCore;

namespace Invent.Persistence.Context
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }
        public DbSet<Domain.Entities.Invent> Invent { get; set; }
    }
}
