using loloprojetoesfiha.Models;
using Microsoft.EntityFrameworkCore;

namespace loloprojetoesfiha.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Agenda> Agendas { get; set; }
    }
}