using Microsoft.EntityFrameworkCore;
using DailyFocus.API.Models;

namespace DailyFocus.API.Data
{
    public class DailyFocusContext : DbContext
    {
        public DailyFocusContext(DbContextOptions<DailyFocusContext> options) : base(options) { }

        public DbSet<Meta> Metas { get; set; }
    }
}
